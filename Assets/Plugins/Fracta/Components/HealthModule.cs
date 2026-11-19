using System;
using UnityEngine;
using UnityEngine.Events;

public class HealthModule : MonoBehaviour
{
    private static readonly float burnDamage = 1f;
    
    public Signal<HealthStatus> OnDamageTaken = new();
    public UnityEvent OnDamageTakenEvent;
    public Signal<GameObject> OnDeath = new();
    public UnityEvent OnDeathEvent;
    
    [SerializeField] private int maxHealth;
    [SerializeField] private bool autoInitialize;
    
    private float _health;
    private float burnDuration;
    private float burnTimer;

    public float Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, maxHealth);
            
            OnDamageTaken.Fire(new HealthStatus(maxHealth, _health));
            OnDamageTakenEvent?.Invoke();

            if (_health == 0)
            {
                OnDeath.Fire(gameObject);
                OnDeathEvent?.Invoke();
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
        _health += flatAmount;
    }

    public void ChangeMaxHealth(float percentage)
    {
        var increment = Mathf.RoundToInt((1 + percentage) * maxHealth);
        maxHealth += increment;
        _health += increment;
    }

    public void ReceiveBurn(float burnDuration)
    {
        this.burnDuration += burnDuration;
    }

    private void Update()
    {
        if (burnDuration > 0)
        {
            burnDuration -= Time.deltaTime;
            burnTimer += Time.deltaTime;
            
            if(burnTimer >= 1)
                Health -= burnDamage;

            if (burnDuration <= 0)
            {
                burnDuration = 0;
                burnTimer = 0;
            }
        }
    }

    public void SetMaxHealth(int parametersMaxHealth)
    {
        maxHealth = parametersMaxHealth;
        _health = maxHealth;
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