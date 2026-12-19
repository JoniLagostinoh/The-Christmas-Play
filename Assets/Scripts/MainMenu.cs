using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private InputActionReference goRight, goLeft, selectButton;

    [Header("Buttons (Easy, Medium, Hard, in that order)")]
    [SerializeField] private Transform[] options;
    [SerializeField] private float selectedScale = 1.25f;

    [Header("Motion")]
    [SerializeField] private Vector3 hiddenOffset = new Vector3(0f, 10f, 0f); // tune until fully off-screen
    [SerializeField, Min(0.01f)] private float slideTime = 0.6f;
    [SerializeField, Min(0f)] private float returnDelay = 1f;

    private static readonly Difficulty[] levels =
        { Difficulty.Easy, Difficulty.Medium, Difficulty.Hard };

    private Vector3 shownPos, hiddenPos;
    private int index;
    private bool inputActive;

    private void Awake()
    {
        shownPos = transform.localPosition;     // where you placed it in the Scene view
        hiddenPos = shownPos + hiddenOffset;
    }

    private void OnEnable()
    {
        goRight.action.Enable(); goLeft.action.Enable(); selectButton.action.Enable();
        goRight.action.started += OnRight;
        goLeft.action.started += OnLeft;
        selectButton.action.started += OnSelect;
        gameManager.GameEnded += OnGameEnded;
    }

    private void OnDisable()
    {
        goRight.action.started -= OnRight;
        goLeft.action.started -= OnLeft;
        selectButton.action.started -= OnSelect;
        gameManager.GameEnded -= OnGameEnded;
    }

    private void Start()
    {
        index = 0;
        Refresh();
        inputActive = true;
    }

    private void OnRight(InputAction.CallbackContext _) => Move(1);
    private void OnLeft(InputAction.CallbackContext _) => Move(-1);

    private void Move(int step)
    {
        if (!inputActive) return;
        index = Mathf.Clamp(index + step, 0, levels.Length - 1);
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < options.Length; i++)
            options[i].localScale = Vector3.one * (i == index ? selectedScale : 1f);
    }

    private void OnSelect(InputAction.CallbackContext _)
    {
        if (!inputActive) return;
        inputActive = false;
        StartCoroutine(StartRoutine(levels[index]));
    }

    private IEnumerator StartRoutine(Difficulty chosen)
    {
        yield return Slide(shownPos, hiddenPos);
        gameManager.StartGame(chosen);   // hands control to ActorSelection
    }

    private void OnGameEnded(double score, int max) => StartCoroutine(ReturnRoutine());

    private IEnumerator ReturnRoutine()
    {
        yield return new WaitForSeconds(returnDelay);
        index = 0;
        Refresh();
        yield return Slide(hiddenPos, shownPos);
        inputActive = true;              // menu owns the input again
    }

    private IEnumerator Slide(Vector3 from, Vector3 to)
    {
        for (float t = 0f; t < slideTime; t += Time.deltaTime)
        {
            transform.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / slideTime));
            yield return null;
        }
        transform.localPosition = to;
    }
}