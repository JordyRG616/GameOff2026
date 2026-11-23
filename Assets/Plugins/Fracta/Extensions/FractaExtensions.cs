using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public static class FractaExtensions
{
    public static T GetRandom<T>(this List<T> list)
    {
        var index = Random.Range(0, list.Count);
        return list[index];
    }
    
    public static async Awaitable AwaitableUntil(Func<bool> condition, CancellationToken cancellationToken)
    {
        while(!condition()){
            cancellationToken.ThrowIfCancellationRequested();
            await Awaitable.NextFrameAsync();
        }
    }

    public static async Task AsTask(this Awaitable a) => await a;
    public static async Task AsTask<T>(this Awaitable<T> a) => await a;
}
