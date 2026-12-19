using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ActorSelection : MonoBehaviour
{
    [SerializeField] private InputActionReference goRight, goLeft, selectButton;

    [Header("Cursor")]
    [SerializeField] private Transform cursor;
    [SerializeField] private Vector3 cursorOffset = new Vector3(0f, 1.5f, 0f); // above the head

    [Header("Select UI Ball Sprite")]
    [SerializeField] public Sprite emptyBall;
    [SerializeField] public Sprite fullBall;

    private IReadOnlyList<BaseActor> actors = Array.Empty<BaseActor>();
    private int current;
    private int maxSelectable = StageDresser.placesPerScene;

    [SerializeField] public List<BaseActor> selectedActors = new();

    public event Action<BaseActor, bool> SelectionChanged;

    public bool IsFull => selectedActors.Count >= maxSelectable;
    public BaseActor Current => actors.Count == 0 ? null : actors[current];

    public void SetActors(IReadOnlyList<BaseActor> cast)
    {
        actors = cast;
        current = 0;
    }

    public void BeginSelection(int limit)
    {
        maxSelectable = limit;
        foreach (var a in selectedActors) SelectionChanged?.Invoke(a, false);
        selectedActors.Clear();
        current = 0;
    }

    private void OnEnable()
    {
        goRight.action.Enable(); goLeft.action.Enable(); selectButton.action.Enable();
        goRight.action.started += OnRight;
        goLeft.action.started += OnLeft;
        selectButton.action.started += OnSelect;
        if (cursor != null) cursor.gameObject.SetActive(true);
    }

    private void OnDisable()
    {
        goRight.action.started -= OnRight;
        goLeft.action.started -= OnLeft;
        selectButton.action.started -= OnSelect;
        if (cursor != null) cursor.gameObject.SetActive(false);   // hidden while the scene plays
    }

    private void LateUpdate()
    {
        // LateUpdate so it runs after the layout/placement moved the actors this frame.
        if (cursor == null) return;
        var actor = Current;
        if (actor == null) return;
        cursor.position = actor.transform.position + cursorOffset;
    }

    private void OnRight(InputAction.CallbackContext _) => Move(1);
    private void OnLeft(InputAction.CallbackContext _) => Move(-1);

    private void Move(int step)
    {
        if (actors.Count == 0) return;
        current = (current + step + actors.Count) % actors.Count;
    }

    private void OnSelect(InputAction.CallbackContext _)
    {
        var actor = Current;
        if (actor == null) return;

        if (selectedActors.Remove(actor))
        {
            actor.transform.GetChild(0).gameObject.TryGetComponent<SpriteRenderer>(out SpriteRenderer SelectUIBall);
            SelectUIBall.sprite = emptyBall;

            SelectionChanged?.Invoke(actor, false);
        }
        else if (!IsFull)
        {
            actor.transform.GetChild(0).gameObject.TryGetComponent<SpriteRenderer>(out SpriteRenderer SelectUIBall);
            SelectUIBall.sprite = fullBall;

            selectedActors.Add(actor);
            SelectionChanged?.Invoke(actor, true);
        }
    }
}