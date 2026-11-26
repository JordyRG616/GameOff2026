using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private HealthModule healthModule;
    [SerializeField] private ParticleSystem damageFeedback;
    [SerializeField] private AudioPlayer audioPlayer;
    [Space]
    [SerializeField] private float speed = 1f;
    [SerializeField] private float damage = 5f;
    [SerializeField] private float hitCooldown = 2f;

    private float hitTimer;
    private Chicken currentTarget;
    private LaneSlot currentLaneSlot;
    private bool frozen;
    private int direction = 1;
        
    public HealthModule HealthModule => healthModule;


    private void Start()
    {
        healthModule.OnDeath.Enlist(ClearTarget);
    }

    private void OnEnable()
    {
        healthModule.Initialize();

        direction = 1;
        transform.localScale = Vector3.one * .21f;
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
        
        if(!frozen)
            transform.position += Vector3.left * (speed * Time.deltaTime * direction);
    }

    public void TakeDamage(float damage)
    {
        healthModule.Health -= damage;
        damageFeedback.Play();
        audioPlayer.Play();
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

        if (other.gameObject.CompareTag("House"))
        {
            var health = other.gameObject.GetComponent<HealthModule>();
            health.Health -= 1;
            healthModule.Health -= 9999;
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
        if(currentTarget == null)
            return;
        
        currentTarget.HealthModule.OnDeath.Delist(ClearTarget);
        currentLaneSlot.OnChickenChanged.Delist(ChangeChicken);
        
        currentTarget = null;
        currentLaneSlot = null;
    }

    public void SetFrozen(float freezeDuration)
    {
        StartCoroutine(ManageFreeze(freezeDuration));
    }

    private IEnumerator ManageFreeze(float freezeDuration)
    {
        frozen = true;
        
        yield return new WaitForSeconds(freezeDuration);
        
        frozen = false;
    }

    public void Charm()
    {
        direction = -1;
        transform.localScale = Vector3.one * -.21f;
    }
}
