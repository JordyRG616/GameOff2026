using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    [SerializeField] private HealthModule healthModule;
    [SerializeField] private ParticleSystem damageFeedback;
    [SerializeField] private AudioPlayer audioPlayer;
    [Space]
    [SerializeField] private bool trapper;
    [SerializeField] private bool floater;
    [SerializeField] private float floatDuration;
    [Space]
    [SerializeField] private float speed = 1f;
    [SerializeField] private float damage = 5f;
    [SerializeField] private float hitCooldown = 2f;
    [SerializeField] private int healthIncrease;

    private BoardManager boardManager;
    private EnemyManager enemyManager;
    
    private float hitTimer;
    private float floatTimer;
    private Chicken currentTarget;
    private LaneSlot currentLaneSlot;
    private bool frozen;
    private int laneIndex;
    private int direction = 1;
    private int verticalMovement = 0;
        
    public HealthModule HealthModule => healthModule;


    private void Start()
    {
        healthModule.OnDeath.Enlist(ClearTarget);
        healthModule.OnDeath.Enlist(UndoTrapperLock);

        enemyManager = FractaManager.GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Enlist(RaiseHealth);
    }

    private void RaiseHealth()
    {
        healthModule.ChangeMaxHealth(healthIncrease);
    }

    private void OnEnable()
    {
        healthModule.Initialize();

        direction = 1;
        transform.localScale = Vector3.one * .21f;
    }
    
    public void SetLane(int rdmIndex)
    {
        laneIndex = rdmIndex;

        if (trapper)
        {
            boardManager = FractaManager.GetManager<BoardManager>();
            var lane = boardManager.GetLane(laneIndex);
            lane.SetShiftLocked(true);
        }
    }

    private void UndoTrapperLock(GameObject _)
    {
        if (trapper)
        {
            var lane = boardManager.GetLane(laneIndex);
            lane.SetShiftLocked(false);
        }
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

        if (floater)
        {
            floatTimer += Time.deltaTime;

            if (floatTimer >= 3f && verticalMovement == 0)
            {
                if (laneIndex == 0)
                {
                    verticalMovement = -1;
                    laneIndex++;
                } else if (laneIndex == 4)
                {
                    verticalMovement = 1;
                    laneIndex--;
                }
                else
                {
                    verticalMovement = (int)Mathf.Sign(Random.Range(-1f, 1f));
                    laneIndex -= verticalMovement;
                }
                
                floatTimer = 0;
            } 
            else if (floatTimer >= floatDuration && verticalMovement != 0)
            {
                verticalMovement = 0;
                floatTimer = 0;
            }
        }

        if (!frozen)
        {
            var dir = Vector3.left + Vector3.up * verticalMovement;
            transform.position += dir * (speed * Time.deltaTime * direction);
        }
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
