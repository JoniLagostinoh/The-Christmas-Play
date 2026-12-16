using System;
using System.Data;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;

public class ActorPlace : MonoBehaviour
{


   


    public ActorRole positionRole;
    public BaseActor OccupantActor;





    public void Init(ActorRole role)
    {
        positionRole = role;
        if (role == ActorRole.None)
            Warning.Error($"WARNING: " + this.name + " has no Role assigned, yet is on stage");
    }

    public void Place(BaseActor actor)
    {

    }
}
