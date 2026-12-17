using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ActorSelection : MonoBehaviour
{
    [SerializeField] private GameObject actorParent;
    [SerializeField] private InputActionReference goRight;
    [SerializeField] private InputActionReference goLeft;
    [SerializeField] private InputActionReference selectButton;

    private int currentSelectedActor = 0;

   
    public List<GameObject> selectedActors = new List<GameObject>();




    
    public GameObject CurrentActor => actorParent.transform.GetChild(currentSelectedActor).gameObject;


    private void OnEnable()
    {
        goRight.action.Enable();
        goLeft.action.Enable();
        selectButton.action.Enable();


        goRight.action.started += SelectRight;
        goLeft.action.started += SelectLeft;
        selectButton.action.started += ChangeActorState;
    }

    private void ChangeActorState(InputAction.CallbackContext context)
    {
       if (!selectedActors.Contains(CurrentActor))
        {
            
            selectedActors.Add(CurrentActor);
            print("Actor added: " + CurrentActor.name );
        } else
        {
            selectedActors.Remove(CurrentActor);
            print("Actor Removed: " + CurrentActor.name);


        }
    }

    private void OnDisable()
    {
        goRight.action.started -= SelectRight;
        goLeft.action.started -= SelectLeft;
        selectButton.action.started -= ChangeActorState;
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

        UnityEngine.Transform selected = actorParent.transform.GetChild(currentSelectedActor);
        print($"Selected: {currentSelectedActor} -> {selected.name}");

        
    }
}