using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ActorPlacer
{
    public static int Resolve(IReadOnlyList<ActorPlace> places,
                              IList<BaseActor> selected,
                              IReadOnlyList<BaseActor> cast)
    {
        var placed = new HashSet<BaseActor>();
        var open = new List<ActorPlace>();
        int correct = 0;

        foreach (var place in places)
        {
            var match = selected.FirstOrDefault(actor => actor.Role == place.positionRole && !placed.Contains(actor));
            if (match != null)
            {
                match.Reveal();
                place.Place(match);
                placed.Add(match);
                correct++;
            }
            else open.Add(place);
        }

        var wrongPicks = selected.Where(actor => !placed.Contains(actor)).OrderBy(random => Random.value);
        var others = cast.Where(actor => !selected.Contains(actor)).OrderBy(random => Random.value);
        var fillers = wrongPicks.Concat(others).ToList();

        foreach (var place in open)
        {
            var pick = fillers.FirstOrDefault(actor => actor.Role != place.positionRole);
            if (pick == null) continue;
            place.Place(pick);
            fillers.Remove(pick);
        }

        return correct;
    }
}