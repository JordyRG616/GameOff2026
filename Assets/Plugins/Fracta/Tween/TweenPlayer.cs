using System;
using Sirenix.OdinInspector;
using UnityEngine;


public class TweenPlayer : SerializedMonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private FractaTween tween;
    [Space]
    [SerializeField] private bool playOnEnable;


    private void OnEnable()
    {
        if (playOnEnable)
            Play();
    }

    public void Play()
    {
        tween.Play(target, destroyCancellationToken);
    }

    public void PlayReverse()
    {
        tween.PlayReverse(target, destroyCancellationToken);
    }
}