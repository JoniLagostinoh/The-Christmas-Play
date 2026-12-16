using System;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;

public class ActorPlace : MonoBehaviour
{


    enum PositionRole
    {
        None,
        Santa,
        Rudolph,
        Elf,
        CoolElf,
    };


    [SerializeField] private PositionRole positionRole;




    private void Start()
    {

      
        if (positionRole == PositionRole.None)
        {
            Warning.Error("WARNING: " + this.name + " has no Role atributed, yet is on Stage"); 
        } else if (true)
        {
            print("Fine");
        }
       
    }
}
