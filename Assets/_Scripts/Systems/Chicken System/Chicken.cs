using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class Chicken : SerializedMonoBehaviour
{
    public Signal<Enemy> OnEnemyHit = new();
    
    [SerializeField] private ChickenParameters parameters;
    [Space]
    [SerializeField] private ParticleSystem mainWeapon;
    [SerializeField] private ParticleSystem shiftWeapon;
    [Space]
    [SerializeField] private Animator animator;
    [SerializeField] private HealthModule healthModule;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private AudioPlayer audioPlayer;
    [Space]
    [SerializeField] private float timeToDrop;
    [SerializeField] private EggDrop eggDrop;
    [SerializeField] private List<ConsumableDrop> consumableDrops;

    protected EnemyManager enemyManager;
    private UIManager uiManager;
    
    private float cooldownTimer;
    private float regenTimer;
    private float dropTimer;

    private int dropCounter;
    
    private bool regenActive = false;
    private bool _shooting = false;
    private bool _dropping = false;


    public HealthModule HealthModule => healthModule;
    public ChickenParameters Parameters => parameters;
    
    public bool Shooting
    {
        get => _shooting;
        set
        {
            cooldownTimer = 0;
            _shooting = value;
        }
    }

    public bool Dropping
    {
        get => _dropping;
        set
        {
            dropTimer = 0;
            _dropping = value;
        }
    }


    protected virtual void Start()
    {
        uiManager = FractaManager.GetManager<UIManager>();
        enemyManager = FractaManager.GetManager<EnemyManager>();
        enemyManager.OnGameOver.Enlist(Stop);
        
        healthModule.Initialize(parameters.maxHealth);
        healthModule.OnDeath.Enlist(Deactivate);
        healthModule.OnDamageTaken.Enlist(DoDamageFeedback);
    }

    private void Stop(bool obj)
    {
        Shooting = false;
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

        ManageDrop();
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
        if(!Shooting || !enemyManager.OnWave)
            return;
        
        cooldownTimer += Time.deltaTime;

        if (cooldownTimer >= parameters.cooldown)
        {
            animator.SetTrigger("Fire");
            cooldownTimer = 0;
        }
    }

    private void ManageDrop()
    {
        if(!Dropping)
            return;
        
        dropTimer += Time.deltaTime;

        if (dropTimer >= timeToDrop)
        {
            Drop();
            dropTimer = 0;
            dropCounter++;
        }
    }

    private void Drop()
    {
        var droppedConsumable = false;
        
        foreach (var item in consumableDrops)
        {
            if (dropCounter > 0 && dropCounter % item.cooldown == 0)
            {
                droppedConsumable = true;
                uiManager.CreateConsumable(item.data);
            }
        }
        
        if (droppedConsumable)
            return;
        
        var egg = Instantiate(eggDrop);
        Vector3 rdmPos = Random.insideUnitCircle.normalized;
        egg.transform.position = rdmPos + transform.position;
    }

    public virtual void Fire()
    {
        mainWeapon.Play();
        audioPlayer?.Play();
    }

    public virtual void Shift()
    {
        StartCoroutine(DoShiftEffect());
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

    public void OnParticleOver()
    {
        Debug.Log("OnParticleOver");
        animator.SetTrigger("Stop");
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
    public float burnDuration;
}

[Serializable]
public class ConsumableDrop
{
    public int cooldown;
    public ConsumableData data;
}