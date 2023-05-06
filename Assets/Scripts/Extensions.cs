using UnityEngine;
using System.Collections.Generic;

public static class Extensions
{
    public static bool IsInteractable(this RaycastHit2D hit)
    {
        return hit.transform.GetComponent<Interactable>();
    }

    public static void Interact(this RaycastHit2D hit, PlayerInteraction caller)
    {
        hit.transform.GetComponent<Interactable>().Interact(caller);
    }

    public static List<T> Shuffle<T>(this List<T> list)
    {
        var rng = new System.Random();
        var n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
        return list;
    }
}
