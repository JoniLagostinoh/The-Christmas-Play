using UnityEngine;
using UnityEngine.InputSystem;

public class ActorSelection : MonoBehaviour
{
    [SerializeField] private GameObject actorParent;
    [SerializeField] private InputActionReference goRight;
    [SerializeField] private InputActionReference goLeft;

    private int currentSelectedActor = 0;

    // Whatever you're doing with the selected actor (enable a highlight, set a target, etc.)
    public Transform CurrentActor => actorParent.transform.GetChild(currentSelectedActor);

    private void OnEnable()
    {
        goRight.action.started += SelectRight;
        goLeft.action.started += SelectLeft;
    }

    private void OnDisable()
    {
        goRight.action.started -= SelectRight;
        goLeft.action.started -= SelectLeft;
    }

    private void Start()
    {
        int count = actorParent.transform.childCount;
        for (int i = 0; i < count; i++)
        {
            print($"Child {i}: {actorParent.transform.GetChild(i).name}");
        }

        if (count > 0)
            currentSelectedActor = 0;
    }

    private void SelectLeft(InputAction.CallbackContext obj) => SelectNextActor(-1);
    private void SelectRight(InputAction.CallbackContext obj) => SelectNextActor(1);

    private void SelectNextActor(int step)
    {
        int count = actorParent.transform.childCount;
        if (count == 0) return;

        // Wrap-around using modulo so we never go out of bounds.
        currentSelectedActor = (currentSelectedActor + step + count) % count;

        Transform selected = actorParent.transform.GetChild(currentSelectedActor);
        print($"Selected: {currentSelectedActor} -> {selected.name}");

        // TODO: do something useful with `selected`, e.g. highlight it
        // selected.GetComponent<...>().Enable();
    }
}