using System;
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
        if (positionRole == PositionRole.None) Console.WriteLine("WARNING: " + this.name + " has no Role atributed, yet is on Stage");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent<BaseActor>(out BaseActor actorInRange))
        {
            var actorRB = actorInRange.GetComponent<Rigidbody2D>();
            actorRB.linearVelocity = Vector3.zero;

            actorInRange.gameObject.transform.position = this.transform.position; //These need to share the same Pivot Point, can be changed if needed
        } else
        {
            Console.WriteLine("Not an Actor");
            print("Nit an Actor");
           
        }



    }


}
