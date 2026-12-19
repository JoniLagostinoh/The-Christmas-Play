using System;
using System.Data;
using Unity.VisualScripting;

using UnityEngine;

public class ActorPlace : MonoBehaviour
{


    [SerializeField] private SpriteRenderer spriteRenderer;

    private Sprite oldSprite;

    public ActorRole positionRole;
    public BaseActor OccupantActor;
    
    
    public bool IsCorrect()
    {
        if (OccupantActor != null && OccupantActor.Role == positionRole)
        {
            return true;
        } else
        {
            return false;
        }
    }

    



    public void Init(ActorRole role)
    {
        positionRole = role;
       
    }

    public void Place(BaseActor actor)
    {
        OccupantActor = actor;
        oldSprite = spriteRenderer.sprite;
        spriteRenderer.sprite = actor.Sprite;
        
    }

    public void Clear()
    {
       // OccupantActor = null;
       
        spriteRenderer.sprite = oldSprite;
        
    }
}
