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


    [SerializeField] private GameObject actorPlacePrefab;


    public List<GameObject> placesInScene = new();

    public int ActorsRequired(Difficulty levelDiff)
    {
        return (int)levelDiff + 1; //happens to work, because Easy needs 2, medium need 3, etc...
    }

    public void DressStage(Difficulty levelDiff, Transform[] places)
    {

        if (DifficultyCheck(levelDiff, places))
        {
            for (int i = 0; i < places.Length; i++)
            {
               placesInScene[i] = Instantiate(actorPlacePrefab, places[i].transform);
            }
        }  
    }


    public void UndressStage(Transform[] places)
    {
        for (int i = 0;i < placesInScene.Count;i++)
        {
            Destroy(placesInScene[i]);
        }
        print("Stage Ready for next scene!");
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
