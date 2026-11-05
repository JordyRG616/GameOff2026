using System;
using UnityEngine;

public class Chicken : MonoBehaviour
{
    [SerializeField] private ChickenParameters parameters;
    [Space]
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private HealthModule healthModule;
    
    private float cooldownTimer;
    private float regenTimer;
    private bool regenActive = false;
    private bool _shooting = false;
    private SpriteRenderer spriteRenderer;

    public HealthModule HealthModule => healthModule;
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


    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        healthModule.Initialize(parameters.maxHealth);
        healthModule.OnDeath.Enlist(Deactivate);
        healthModule.OnDamageTaken.Enlist(DoDamageFeedback);
    }

    private void DoDamageFeedback(HealthStatus status)
    {
        regenActive = false;
        regenTimer = 0;

        var color = Color.Lerp(Color.softRed, Color.white, status.healthPercentage);
        spriteRenderer.color = color;
    }

    private void Deactivate(GameObject obj)
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        ManageRegen();

        ManageShooting();
    }

    private void ManageRegen()
    {
        if (regenActive)
        {
            regenTimer += Time.deltaTime;

            if (regenTimer >= 1)
            {
                healthModule.Health += parameters.regen;
                regenTimer = 0;
            }
        }
        
        regenTimer += Time.deltaTime;

        if (regenTimer >= 10f)
        {
            regenActive = true;
            regenTimer = 0;
        }
    }

    private void ManageShooting()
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

    public void TakeDamage(float damage)
    {
        healthModule.Health -= damage;
    }
}

[Serializable]
public class ChickenParameters
{
    public int maxHealth;
    public int regen;
    public float damage;
    public float cooldown;
}