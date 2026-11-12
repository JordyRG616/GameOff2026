using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class Chicken : SerializedMonoBehaviour
{
    public Signal<Enemy> OnEnemyHit = new();
    
    [SerializeField] private ChickenParameters parameters;
    [Space]
    [SerializeField] private ParticleSystem mainWeapon;
    [SerializeField] private ParticleSystem shiftWeapon;
    [SerializeField] private HealthModule healthModule;
    [Space]
    [SerializeField] private PassiveEffect passiveEffectTemplate;
    [Space] 
    [SerializeField] private UnityEvent AoEActivationEvent;
    [SerializeField] private UnityEvent AoEDeactivationEvent;

    
    private float cooldownTimer;
    private float regenTimer;
    private bool regenActive = false;
    private bool _shooting = false;
    private SpriteRenderer spriteRenderer;

    private PassiveEffect currentPassiveEffect;
    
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


    protected virtual void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        healthModule.Initialize(parameters.maxHealth);
        healthModule.OnDeath.Enlist(Deactivate);
        healthModule.OnDamageTaken.Enlist(DoDamageFeedback);

        currentPassiveEffect = passiveEffectTemplate.Clone();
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

    protected virtual void Fire()
    {
        mainWeapon.Play();
    }

    public virtual void Shift()
    {
        StartCoroutine(DoShiftEffect());
    }

    public void ApplyPassive(Chicken targetChicken)
    {
        currentPassiveEffect?.ApplyToChicken(targetChicken);
    }

    public void RemovePassive(Chicken targetChicken)
    {
        currentPassiveEffect?.RemoveFromChicken(targetChicken);
    }

    private IEnumerator DoShiftEffect()
    {
        shiftWeapon?.Play();
        
        yield return new WaitForSeconds(parameters.shiftDuration);
        
        shiftWeapon?.Stop();
        Shooting = true;
    }

    public void TakeDamage(float damage)
    {
        healthModule.Health -= damage;
    }

    public void SetAoEActive(bool active)
    {
        if(active)
            AoEActivationEvent?.Invoke();
        else
            AoEDeactivationEvent?.Invoke();
    }
}

[Serializable]
public class ChickenParameters
{
    public int maxHealth;
    public int regen;
    public float damage;
    public float cooldown;
    public float shiftDuration;
}