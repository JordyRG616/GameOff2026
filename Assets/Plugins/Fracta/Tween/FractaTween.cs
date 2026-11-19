using System;
using System.Collections;
using System.Threading;
using UnityEngine;

[System.Serializable]
public abstract class FractaTween
{
    [HideInInspector] public Signal OnStart = new();
    [HideInInspector] public Signal OnEnd = new();
    
    [SerializeField] protected float duration;
    [Space]
    [SerializeField] protected AnimationCurve curve;
    [SerializeField] protected AnimationCurve reverseCurve;
    
    public virtual async void Play(GameObject target, CancellationToken token)
    {
        var task = PlayRoutine(target, token).AsTask();
        try
        {
            OnStart.Fire();
            
            await task;
            
            OnEnd.Fire();
        }
        catch (OperationCanceledException e)
        {
            Console.WriteLine(e.Source);
        }
    }

    public virtual async void PlayReverse(GameObject target, CancellationToken token)
    {
        var task = ReverseRoutine(target, token).AsTask();
        try
        {
            OnStart.Fire();
            
            await task;
            
            OnEnd.Fire();
        }
        catch (OperationCanceledException e)
        {
            Console.WriteLine(e.Source);
        }
    }

    protected virtual async Awaitable PlayRoutine(GameObject target, CancellationToken token)
    {
        await Awaitable.NextFrameAsync(token);
    }

    protected virtual async Awaitable ReverseRoutine(GameObject target, CancellationToken token)
    {
        await Awaitable.NextFrameAsync(token);
    }
}

[System.Serializable]
public class PositionTween : FractaTween
{
    [SerializeField] private Vector3 startPosition;
    [SerializeField] private Vector3 targetPosition;

    
    protected override async Awaitable PlayRoutine(GameObject target, CancellationToken token)
    {
        var time = 0f;

        while (time < duration)
        {
            var position = Vector3.Lerp(startPosition, targetPosition, curve.Evaluate(time / duration));
            target.transform.position = position;
            
            time += Time.deltaTime;
            await Awaitable.NextFrameAsync(token);
        }
    }

    protected override async Awaitable ReverseRoutine(GameObject target, CancellationToken token)
    {
        var time = 0f;

        while (time < duration)
        {
            var position = Vector3.Lerp(targetPosition, startPosition, reverseCurve.Evaluate(time / duration));
            target.transform.position = position;
            
            time += Time.deltaTime;
            await Awaitable.NextFrameAsync(token);
        }
    }
}

[System.Serializable]
public class RectSizeTween : FractaTween
{
    [SerializeField] private Vector2 startPosition;
    [SerializeField] private Vector2 targetPosition;


    protected override async Awaitable PlayRoutine(GameObject target, CancellationToken token)
    {
        var time = 0f;
        var rect = target.transform as RectTransform;

        while (time < duration)
        {
            var size = Vector2.Lerp(startPosition, targetPosition, curve.Evaluate(time / duration));
            rect.sizeDelta = size;
            
            time += Time.deltaTime;
            await Awaitable.NextFrameAsync(token);
        }
    }

    protected override async Awaitable ReverseRoutine(GameObject target, CancellationToken token)
    {
        var time = 0f;
        var rect = target.transform as RectTransform;

        while (time < duration)
        {
            var size = Vector2.Lerp(targetPosition, startPosition, curve.Evaluate(time / duration));
            rect.sizeDelta = size;
            
            time += Time.deltaTime;
            await Awaitable.NextFrameAsync(token);
        }
    }
}

[System.Serializable]
public class ColorTween : FractaTween
{
    private Action<Color> OnColorApplied;
    
    [SerializeField] private Gradient gradient;


    private void SetCallback(GameObject target)
    {
        if (target.TryGetComponent(out SpriteRenderer spriteRenderer))
        {
            OnColorApplied = color => spriteRenderer.color = color;
            return;
        }

        if (target.TryGetComponent(out UnityEngine.UI.Image image))
        {
            OnColorApplied = color => image.color = color;
            return;
        }

        OnColorApplied = null;
    }
    
    protected override async Awaitable PlayRoutine(GameObject target, CancellationToken token)
    {
        var time = 0f;

        SetCallback(target);
        
        while (time < duration)
        {
            var color = gradient.Evaluate(curve.Evaluate(time / duration));
            OnColorApplied?.Invoke(color);
            
            time += Time.deltaTime;
            await Awaitable.NextFrameAsync(token);
        }
    }
    
    protected override async Awaitable ReverseRoutine(GameObject target, CancellationToken token)
    {
        var time = 0f;

        SetCallback(target);
        
        while (time < duration)
        {
            var color = gradient.Evaluate(reverseCurve.Evaluate(1 - time / duration));
            OnColorApplied?.Invoke(color);
            
            time += Time.deltaTime;
            await Awaitable.NextFrameAsync(token);
        }
    }
}