using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Cast : MonoBehaviour
{
    [SerializeField] private List<BaseActor> allActors;   // place all actors on stage
    [SerializeField] private bool logSecretRoles = true;  // handy while testing :3
    [SerializeField] private RoleSpriteLibrary roleSpriteLibrary;


    private readonly List<BaseActor> active = new();
    public List<BaseActor> Active => active;




    public void Assemble(Difficulty difficulty, List<ActorRole> playableRoles)
    {

        int count = difficulty.ActorCount();
        if (count > allActors.Count || count < playableRoles.Count)
        {
            Debug.LogError($"{difficulty} needs {count} actors; have {allActors.Count} " +
                           $"and {playableRoles.Count} playable roles", this);
            return;
        }




        // Each playable role once, the rest are decoys, then shuffle.
        var deck = playableRoles.ToList();
        while (deck.Count < count) deck.Add(ActorRole.Extra);
        deck = deck.OrderBy(actors => Random.value).ToList();

        var actors = allActors.OrderBy(actors => Random.value).ToList();
        active.Clear();



        for (int i = 0; i < actors.Count; i++)
        {
            bool inCast = i < count;
            actors[i].gameObject.SetActive(inCast);
            actors[i].transform.SetSiblingIndex(i);
            if (!inCast) continue;

            actors[i].AssignRole(deck[i], roleSpriteLibrary.Get(deck[i]));
            active.Add(actors[i]);

            if (logSecretRoles) Debug.Log("Cast: " + actors[i].name + " is acctually " + deck[i]);
        }
    }


 
}