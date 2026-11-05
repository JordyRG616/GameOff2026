using System.Collections.Generic;
using UnityEngine;

public static class FractaExtensions
{
    public static T GetRandom<T>(this List<T> list)
    {
        var index = Random.Range(0, list.Count);
        return list[index];
    }
}
