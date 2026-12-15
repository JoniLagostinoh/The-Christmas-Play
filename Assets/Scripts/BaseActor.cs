using System;
using Unity.VisualScripting;
using UnityEngine;

public class BaseActor : Draggable
{
  
    public enum ActorRole
    {
        None,
        Santa,
        Rudolph,
        Elf,
        CoolElf,
    }


    [SerializeField] private ActorRole Role;
    Vector3 restPosition;

    [Header("Body Stuff")]

    [SerializeField] Sprite Face;
    [SerializeField] Sprite Body;





    protected override void Awake()
    {
        base.Awake();
        restPosition = transform.position;
    }

    private void Start()
    {
        transform.parent = null;
        transform.position = restPosition;


        if (Role == ActorRole.None) Warning.Error("WARNING: " + this.name + " has no Role atributed, yet is on BackstageStage");

    }

    public void ReturnToRestPosition()
    {
        this.transform.position = restPosition;
    }



    void ACtorSelected()
    {

    }

}
