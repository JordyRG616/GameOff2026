using System;
using UnityEngine;

public class Chicken : MonoBehaviour
{
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private float cooldown;
    
    private float cooldownTimer;

    private bool _shooting = false;

    public bool Shooting
    {
        get => _shooting;
        set
        {
            _shooting = value;
            cooldownTimer = 0;
        }
    }

    private void Update()
    {
        if(!Shooting)
            return;
        
        cooldownTimer += Time.deltaTime;

        if (cooldownTimer >= cooldown)
        {
            Fire();
            cooldownTimer = 0;
        }
    }

    private void Fire()
    {
        particle.Play();
    }
}
