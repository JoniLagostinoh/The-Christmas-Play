using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Input-agnostic drag system built on the New Input System.
/// No Update / LateUpdate / FixedUpdate: dragging runs in a coroutine driven by a float timer,
/// so it can be rate-limited (targetFps) and synced to physics (WaitForFixedUpdate).
///
/// Setup:
///  - dragAction    : Button action (Mouse LMB, Touch press, Gamepad South, ...)
///  - pointerAction : Vector2 action returning a SCREEN position (Mouse/Pointer position, Touch position)   [Pointer mode]
///  - moveAction    : Vector2 action returning an axis/delta (Gamepad stick, D-pad, ...)                    [Axis mode]
///  - The object needs a Collider / Collider2D if requireHitOnPress is true.
///  - Actions are enabled by this component and left enabled (they may be shared).
/// </summary>
[DisallowMultipleComponent]
public class Draggable : MonoBehaviour
{
    public enum DragMode { Pointer, Axis }

    [Header("Input (New Input System)")]
    [SerializeField] private DragMode mode = DragMode.Pointer;
    [Tooltip("Button action. Pressed = begin drag, released = end drag.")]
    [SerializeField] private InputActionReference dragAction;
    [Tooltip("Pointer mode: Vector2 screen position.")]
    [SerializeField] private InputActionReference pointerAction;
    [Tooltip("Axis mode: Vector2 movement (stick / dpad).")]
    [SerializeField] private InputActionReference moveAction;

    [Header("Picking")]
    [Tooltip("Only start dragging if the press happens over this object (raycast from the pointer).")]
    [SerializeField] private bool requireHitOnPress = true;
    [SerializeField] private LayerMask hitMask = ~0;
    [SerializeField] private Camera dragCamera;

    [Header("Movement")]
    [Tooltip("Higher = snappier. 0 = snap exactly to the target.")]
    [SerializeField, Min(0f)] private float followSharpness = 25f;
    [Tooltip("Axis mode: world units per second.")]
    [SerializeField, Min(0f)] private float axisSpeed = 8f;

    [Header("Update Rate (replaces Update)")]
    [Tooltip("Drag samples per second. 0 = every frame. Ignored when a Rigidbody syncs to FixedUpdate.")]
    [SerializeField, Min(0)] private int targetFps = 60;
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Physics")]
    [Tooltip("If a Rigidbody/Rigidbody2D is present, move it in the physics step and make it kinematic while dragged.")]
    [SerializeField] private bool syncWithPhysics = true;
    [SerializeField] private bool throwOnRelease = true;
    [SerializeField, Min(0f)] private float throwMultiplier = 1f;

    [Header("Events")]
    public UnityEvent<Draggable> onDragStarted;
    public UnityEvent<Draggable> onDragEnded;

    /// <summary>Fired at each drag step with the new world position.</summary>
    public event Action<Draggable, Vector3> Dragging;

    /// <summary>The draggable currently being dragged (only one at a time).</summary>
    public static Draggable Current { get; private set; }

    // With "Enter Play Mode Options > Reload Domain" disabled, statics survive between play sessions,
    // leaving a stale Current that blocks every BeginDrag(). Reset it on every play start.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Current = null;

    [Header("Debug")]
    [SerializeField] private bool debugLogs = false;
    private void Log(string msg) { if (debugLogs) Debug.Log($"[Draggable:{name}] {msg}", this); }

    public bool IsDragging => dragRoutine != null;
    public Vector3 Velocity { get; private set; }

    private Rigidbody rb3D;
    private Rigidbody2D rb2D;
    private bool wasKinematic;
    private RigidbodyType2D previousBodyType2D;

    private Coroutine dragRoutine;
    private Plane dragPlane;
    private Vector3 grabOffset;

    protected virtual void Awake()
    {
        rb3D = GetComponent<Rigidbody>();
        rb2D = GetComponent<Rigidbody2D>();
        if (dragCamera == null) dragCamera = Camera.main;
    }

    private void OnEnable()
    {
        Enable(dragAction);
        Enable(pointerAction);
        Enable(moveAction);

        if (dragAction != null)
        {
            dragAction.action.started += OnPress;
            dragAction.action.canceled += OnRelease;
        }
    }

    private void OnDisable()
    {
        if (dragAction != null)
        {
            dragAction.action.started -= OnPress;
            dragAction.action.canceled -= OnRelease;
        }
        EndDrag(false);
    }

    private static void Enable(InputActionReference reference)
    {
        if (reference != null && !reference.action.enabled)
            reference.action.Enable();
    }

    // ---------------------------------------------------------------- Input callbacks

    private void OnPress(InputAction.CallbackContext ctx)
    {
        Log("Press received");
        if (IsDragging) { Log("Ignored: already dragging"); return; }

        if (mode == DragMode.Pointer && requireHitOnPress)
        {
            if (!TryGetPointerRay(out Ray ray)) { Log("Ignored: no pointer ray (pointerAction/camera missing?)"); return; }
            if (!IsHitBy(ray)) { Log("Ignored: raycast did not hit this object's collider (check layer mask / camera)"); return; }
        }

        Log($"BeginDrag returned {BeginDrag()}");
    }

    private void OnRelease(InputAction.CallbackContext ctx) => EndDrag(true);

    // ---------------------------------------------------------------- Public API

    /// <summary>Start dragging. Can be called from code (e.g. a controller "focus" system).</summary>
    public bool BeginDrag()
    {
        if (IsDragging) return false;
        if (Current != null && Current != this) { Log($"Blocked: Current is '{Current.name}'"); return false; }
        if (dragCamera == null) dragCamera = Camera.main;
        if (dragCamera == null) { Debug.LogWarning("Draggable: no camera found.", this); return false; }

        Current = this;
        Velocity = Vector3.zero;

        // Plane facing the camera, passing through the object.
        dragPlane = new Plane(-dragCamera.transform.forward, transform.position);

        grabOffset = Vector3.zero;
        if (mode == DragMode.Pointer && TryGetPointerWorldPoint(out Vector3 world))
            grabOffset = transform.position - world;

        MakeKinematic();
        dragRoutine = StartCoroutine(DragRoutine());
        onDragStarted?.Invoke(this);
        return true;
    }

    /// <summary>Stop dragging.</summary>
    public void EndDrag(bool applyThrow = true)
    {
        if (!IsDragging) return;

        StopCoroutine(dragRoutine);
        dragRoutine = null;

        Vector3 releaseVelocity = Velocity;
        RestorePhysics();

        if (applyThrow && throwOnRelease)
            ApplyThrow(releaseVelocity * throwMultiplier);

        if (Current == this) Current = null;
        onDragEnded?.Invoke(this);
    }

    // ---------------------------------------------------------------- Drag loop (no Update)

    private IEnumerator DragRoutine()
    {
        bool usePhysics = syncWithPhysics && (rb3D != null || rb2D != null);
        YieldInstruction wait = usePhysics ? new WaitForFixedUpdate() : null; // null = next frame
        float interval = (!usePhysics && targetFps > 0) ? 1f / targetFps : 0f;

        float timer = 0f;
        Vector3 current = transform.position;
        Vector3 target = current;

        while (true)
        {
            yield return wait;

            float dt = usePhysics ? Time.fixedDeltaTime
                     : useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

            // Float timer: accumulate and only step once the interval has elapsed.
            timer += dt;
            if (timer < interval) continue;
            float step = timer;
            timer = 0f;
            if (step <= 0f) continue;

            // 1) Resolve target from whichever input device is bound.
            if (mode == DragMode.Pointer)
            {
                if (TryGetPointerWorldPoint(out Vector3 world))
                    target = world + grabOffset;
            }
            else if (moveAction != null)
            {
                Vector2 axis = moveAction.action.ReadValue<Vector2>();
                UnityEngine.Transform ct = dragCamera.transform;
                target += (ct.right * axis.x + ct.up * axis.y) * (axisSpeed * step);
            }

            // 2) Frame-rate independent smoothing.
            float t = followSharpness <= 0f ? 1f : 1f - Mathf.Exp(-followSharpness * step);
            Vector3 next = Vector3.Lerp(current, target, t);

            // 3) Velocity estimate (smoothed) for throwing.
            Vector3 instant = (next - current) / step;
            Velocity = Vector3.Lerp(Velocity, instant, 0.5f);

            current = next;
            MoveTo(current);
            Dragging?.Invoke(this, current);
        }
    }

    // ---------------------------------------------------------------- Helpers

    private bool TryGetPointerRay(out Ray ray)
    {
        ray = default;

        if (pointerAction == null || pointerAction.action == null)
        {
            Debug.LogError("Draggable: 'Pointer Action' is not assigned on this component instance.", this);
            return false;
        }

        if (dragCamera == null) dragCamera = Camera.main;
        if (dragCamera == null && Camera.allCamerasCount > 0) dragCamera = Camera.allCameras[0];
        if (dragCamera == null)
        {
            Debug.LogError("Draggable: no camera found. Tag your camera 'MainCamera' or assign 'Drag Camera' in the inspector.", this);
            return false;
        }

        ray = dragCamera.ScreenPointToRay(pointerAction.action.ReadValue<Vector2>());
        return true;
    }

    private bool TryGetPointerWorldPoint(out Vector3 world)
    {
        world = default;
        if (!TryGetPointerRay(out Ray ray)) return false;
        if (!dragPlane.Raycast(ray, out float enter)) return false;
        world = ray.GetPoint(enter);
        return true;
    }

    private bool IsHitBy(Ray ray)
    {
        if (Physics.Raycast(ray, out RaycastHit hit3D, Mathf.Infinity, hitMask) &&
            hit3D.collider.transform.IsChildOf(transform))
            return true;

        RaycastHit2D hit2D = Physics2D.GetRayIntersection(ray, Mathf.Infinity, hitMask);
        return hit2D.collider != null && hit2D.collider.transform.IsChildOf(transform);
    }

    private void MoveTo(Vector3 position)
    {
        if (rb3D != null && syncWithPhysics) rb3D.MovePosition(position);
        else if (rb2D != null && syncWithPhysics) rb2D.MovePosition(position);
        else transform.position = position;
    }

    private void MakeKinematic()
    {
        if (!syncWithPhysics) return;

        if (rb3D != null)
        {
            wasKinematic = rb3D.isKinematic;
            rb3D.isKinematic = true;
        }
        else if (rb2D != null)
        {
            previousBodyType2D = rb2D.bodyType;
            rb2D.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void RestorePhysics()
    {
        if (!syncWithPhysics) return;

        if (rb3D != null) rb3D.isKinematic = wasKinematic;
        else if (rb2D != null) rb2D.bodyType = previousBodyType2D;
    }

    private void ApplyThrow(Vector3 velocity)
    {
        if (rb3D != null && !rb3D.isKinematic)
        {
#if UNITY_6000_0_OR_NEWER
            rb3D.linearVelocity = velocity;
#else
            rb3D.velocity = velocity;
#endif
        }
        else if (rb2D != null && rb2D.bodyType == RigidbodyType2D.Dynamic)
        {
#if UNITY_6000_0_OR_NEWER
            rb2D.linearVelocity = velocity;
#else
            rb2D.velocity = velocity;
#endif
        }
    }
}