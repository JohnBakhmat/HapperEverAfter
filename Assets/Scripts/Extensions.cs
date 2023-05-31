using UnityEngine;
using System.Collections.Generic;

using Abstract;

using Player;

public static class Extensions
{
    public static bool IsInteractable(this RaycastHit2D hit)
    {
        return hit.transform.TryGetComponent<Interactable>(out _);
    }

    public static void Interact(this RaycastHit2D hit, PlayerInteraction caller)
    {
        hit.transform.GetComponent<Interactable>().TryInteract(caller);
    }
    
    public static List<T> Shuffle<T>(this List<T> list, System.Random rng) {
        var n = list.Count;
        while (n > 1)
        {
            n--;
            var k = rng.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
        return list;
    }
    public static List<T> Shuffle<T>(this List<T> list,string seed)
    {
        return list.Shuffle(new System.Random(seed.GetHashCode()));
    }

    
    public static List<T> Shuffle<T>(this List<T> list) => list.Shuffle("johnbakhmat");
}
