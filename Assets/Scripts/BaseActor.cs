using UnityEngine;

public class BaseActor : MonoBehaviour
{
    [Header("Ball Stuff")]
    [SerializeField] private Sprite emptyBall;
    [SerializeField] private Sprite fullBall;

    public ActorRole Role = ActorRole.None;

    private SpriteRenderer body;
    private Sprite mannequin;     // the starting sprite, change in the Instance inside the Editor
    private Sprite roleSprite;    // what this actor looks like once revealed

    public Sprite Sprite => Body.sprite;

    private SpriteRenderer Body
    {
        get
        {
            if (body == null)
            {
                body = GetComponent<SpriteRenderer>();
                mannequin = body.sprite;
            }
            return body;
        }
    }

    // Called by Cast every new game: new role, back to mannequin.
    public void AssignRole(ActorRole role, Sprite spriteForRole)
    {
        Role = role;
        roleSprite = spriteForRole;
        Body.sprite = mannequin;
    }

    // Called when the player guessed this actor's role correctly.
    public void Reveal()
    {
        if (roleSprite != null) Body.sprite = roleSprite;
    }

    public void EmptyBalls()
    {
        if (transform.childCount > 0 &&
            transform.GetChild(0).TryGetComponent(out SpriteRenderer ball))
            ball.sprite = emptyBall;
    }
}