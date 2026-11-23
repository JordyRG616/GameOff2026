using System;
using UnityEngine;

public class HealthModule : MonoBehaviour
{
    private static readonly float burnDamage = .5f;
    
    public Signal<HealthStatus> OnDamageTaken = new();
    public Signal<GameObject> OnDeath = new();
    
    [SerializeField] private int maxHealth;
    [SerializeField] private bool autoInitialize;
    
    private float _health;
    private int burnStacks;
    private float burnDuration;
    private float burnTimer;

    public float Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, maxHealth);
            OnDamageTaken.Fire(new HealthStatus(maxHealth, _health));

            if (_health == 0)
            {
                OnDeath.Fire(gameObject);
            }
        }
    }


    private void Start()
    {
        if (autoInitialize)
        {
            Initialize();
        }
    }

    public void Initialize()
    {
        _health = maxHealth;
    }
    
    public void Initialize(int maxHealthOverride)
    {
        maxHealth = maxHealthOverride;
        _health = maxHealth;
    }

    public void ChangeMaxHealth(int flatAmount)
    {
        maxHealth += flatAmount;
        Health += flatAmount;
    }

    public void ChangeMaxHealth(float percentage)
    {
        var increment = Mathf.RoundToInt((1 + percentage) * maxHealth);
        maxHealth += increment;
        Health += increment;
    }

    public void ReceiveBurn(float burnDuration)
    {
        burnStacks++;
        this.burnDuration += burnDuration;
    }

    private void Update()
    {
        if (burnDuration > 0)
        {
            burnDuration -= Time.deltaTime;
            burnTimer += Time.deltaTime;

            if (burnTimer >= 1)
            {
                Health -= burnDamage * burnStacks;
                burnStacks--;
            }

            if (burnDuration <= 0)
            {
                burnDuration = 0;
                burnTimer = 0;
            }
        }
    }
}

public struct HealthStatus
{
    public int maxHealth;
    public float currentHealth;
    public float healthPercentage;


    public HealthStatus(int maxHealth, float currentHealth)
    {
        this.maxHealth = maxHealth;
        this.currentHealth = currentHealth;
        healthPercentage = currentHealth / maxHealth;
    }
}