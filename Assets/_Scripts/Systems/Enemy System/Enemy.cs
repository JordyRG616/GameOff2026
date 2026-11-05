using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private HealthModule healthModule;
    [SerializeField] private ParticleSystem damageFeedback;
    [Space]
    [SerializeField] private float speed = 1f;
    [SerializeField] private float damage = 5f;
    [SerializeField] private float hitCooldown = 2f;

    private float hitTimer;
    private Chicken currentTarget;
    private LaneSlot currentLaneSlot;
        
    public HealthModule HealthModule => healthModule;


    private void OnEnable()
    {
        healthModule.Initialize();
    }

    private void Update()
    {
        if (currentTarget != null)
        {
            hitTimer += Time.deltaTime;

            if (hitTimer >= hitCooldown)
            {
                currentTarget.TakeDamage(damage);
                hitTimer = 0;
            }
            
            return;
        }
        
        transform.position += Vector3.left * (speed * Time.deltaTime);
    }

    public void TakeDamage(float damage)
    {
        healthModule.Health -= damage;
        damageFeedback.Play();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.TryGetComponent(out LaneSlot slot))
        {
            if (slot.HasLivingChicken)
            {
                currentLaneSlot = slot;
                currentLaneSlot.OnChickenChanged.Enlist(ChangeChicken);
                SetTarget(slot.Chicken);
                hitTimer = 0f;
            }
        }
    }

    private void ChangeChicken(Chicken chicken)
    {
        currentTarget.HealthModule.OnDeath.Delist(ClearTarget);
        SetTarget(chicken);
    }

    private void SetTarget(Chicken chicken)
    {
        currentTarget = chicken;
        currentTarget.HealthModule.OnDeath.Enlist(ClearTarget);
        currentTarget.TakeDamage(damage);
    }

    private void ClearTarget(GameObject obj)
    {
        currentTarget.HealthModule.OnDeath.Delist(ClearTarget);
        currentLaneSlot.OnChickenChanged.Delist(ChangeChicken);
        
        currentTarget = null;
        currentLaneSlot = null;
    }
}
