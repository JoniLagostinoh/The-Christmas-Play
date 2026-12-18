using System.Collections.Generic;
using UnityEngine;

public static class ActorPlacer
{
    /// Correct actors go to their place; everyone else is shuffled into the leftover places.
    /// Also Returns how many actors landed in the right place.
    public static int Resolve(IList<ActorPlace> places, IList<BaseActor> selected)
    {
        var pool = new List<BaseActor>(selected);
        var open = new List<ActorPlace>();
        int correct = 0;

        foreach (var place in places)
        {
            var match = pool.Find(a => a.Role == place.positionRole);
            if (match != null)
            {
                place.Place(match);
                pool.Remove(match);
                correct++;
                
            }
            else open.Add(place);
        }

        // Fisher-Yates shuffle for the wrong actors
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        for (int i = 0; i < open.Count && i < pool.Count; i++)
            open[i].Place(pool[i]);

        return correct;
    }
}