using UnityEngine;

public class HealthModule : MonoBehaviour
{
    public Signal<HealthStatus> OnDamageTaken = new();
    public Signal<GameObject> OnDeath = new();
    
    [SerializeField] private int maxHealth;
    
    private float _health;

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