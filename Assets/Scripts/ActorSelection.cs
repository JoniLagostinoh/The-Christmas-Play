using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ActorSelection : MonoBehaviour
{
    [SerializeField] private InputActionReference goRight, goLeft, selectButton;

    private IReadOnlyList<BaseActor> actors = Array.Empty<BaseActor>();
    private int current;
    private int maxSelectable = StageDresser.placesPerScene;

    public readonly List<BaseActor> selectedActors = new();
    public event Action<int> CursorMoved;                  // highlight UI
    public event Action<BaseActor, bool> SelectionChanged; // tick/cross UI + Confirm button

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
        CursorMoved?.Invoke(current);
    }

    private void OnEnable()
    {
        goRight.action.Enable(); goLeft.action.Enable(); selectButton.action.Enable();
        goRight.action.started += OnRight;
        goLeft.action.started += OnLeft;
        selectButton.action.started += OnSelect;
    }

    private void OnDisable()
    {
        goRight.action.started -= OnRight;
        goLeft.action.started -= OnLeft;
        selectButton.action.started -= OnSelect;
    }

    private void OnRight(InputAction.CallbackContext action) => Move(1);
    private void OnLeft(InputAction.CallbackContext action) => Move(-1);

    private void Move(int step)
    {
        if (actors.Count == 0) return;
        current = (current + step + actors.Count) % actors.Count;
        CursorMoved?.Invoke(current);
    }

    private void OnSelect(InputAction.CallbackContext _)
    {
        var actor = Current;
        if (actor == null) return;

        if (selectedActors.Remove(actor))
            SelectionChanged?.Invoke(actor, false);
        else if (!IsFull)
        {
            selectedActors.Add(actor);
            SelectionChanged?.Invoke(actor, true);
        }
    }
}