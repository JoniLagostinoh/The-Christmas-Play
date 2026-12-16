using Unity.VisualScripting;
using UnityEngine;

public class BaseActor : MonoBehaviour
{
    [SerializeField] private ActorRole role;

    [Header("Body Stuff")]
    [SerializeField] private Sprite face;
    [SerializeField] private Sprite body;

    private Vector3 restPosition;
    public ActorRole Role => role;


    private void Awake()
    {
        restPosition = transform.position;
    }

    private void Start()
    {
        if (role == ActorRole.None)
            Warning.Error($"WARNING: " + this.name + " has no Role assigned, yet is Backstage");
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