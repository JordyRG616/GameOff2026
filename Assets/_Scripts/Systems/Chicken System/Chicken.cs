using System;
using UnityEngine;

public class Chicken : MonoBehaviour
{
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private ChickenParameters parameters;
    
    private float cooldownTimer;
    private bool _shooting = false;

    public ChickenParameters Parameters => parameters;
    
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

        if (cooldownTimer >= parameters.cooldown)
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

[Serializable]
public class ChickenParameters
{
    public int maxHealth;
    public float damage;
    public float cooldown;
}