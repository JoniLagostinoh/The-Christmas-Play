using UnityEngine;

public class BaseActor : MonoBehaviour
{
    [Header("Body Stuff")]
    [SerializeField] private Sprite face;
    [SerializeField] private Sprite body;


    private Vector3 restPosition;
     public ActorRole Role = ActorRole.None;



    private void Awake() 
    {
        restPosition = transform.position;
    }


    public void AssignRole(ActorRole role)
    { 
        Role = role; 
    }
    
    public void MoveTo(Vector3 position)
    { 
        transform.position = position;
    }

    public void ReturnToRestPosition() 
    {
        transform.position = restPosition;
    }
}