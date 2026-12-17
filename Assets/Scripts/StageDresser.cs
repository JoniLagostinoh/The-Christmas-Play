using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class StageDresser : MonoBehaviour
{

  public enum Difficulty
    {
        Easy,
        Medium,
        Hard,
        Master,
    };


    [SerializeField] private ActorPlace actorPlacePrefab;


    public const int placesPerScene = 2;

    public List<ActorPlace> placesInScene = new();



    public bool DressStage(ScenePrompt prompt, Transform[] spots)
    {
        if (spots.Length != placesPerScene)
        {
            Debug.LogError($"Stage needs exactly {placesPerScene} spots (got {spots.Length})", this);
            return false;
        }

        UndressStage();




        // Randomize which spot gets which role so position never gives the answer away.
        var roles = new[] { prompt.roleA, prompt.roleB };
        if (Random.value < 0.5f) (roles[0], roles[1]) = (roles[1], roles[0]); //Swap Roles 50% of the time

        for (int i = 0; i < placesPerScene; i++)
        {
            var place = Instantiate(actorPlacePrefab, spots[i]);
            place.Init(roles[i]);
            placesInScene.Add(place);
        }
        return true;
    }

    public void UndressStage()
    {
        foreach (var places in placesInScene)
            if (places != null)
            {
                Destroy(places.gameObject);
            }
        placesInScene.Clear();
    }
}



bool DifficultyCheck(Difficulty declaredDiff, Transform[] declaredPlaces)
    {
        if (declaredDiff == Difficulty.Easy && declaredPlaces.Length != 1)
        {
            return false;
        }
        if (declaredDiff == Difficulty.Medium && declaredPlaces.Length != 2)
        {
            return false;
        }
        if (declaredDiff == Difficulty.Hard && declaredPlaces.Length != 3)
        {
            return false;
        }
        if (declaredDiff == Difficulty.Master && declaredPlaces.Length != 4)
        {
            return false;
        }


        return true;

    }

}
