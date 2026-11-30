using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class LaneSlot : MonoBehaviour, IPointerClickHandler
{
    public Signal OnShiftDone = new Signal();
    public Signal<Chicken> OnChickenChanged = new();
    
    [SerializeField] private bool isBackSlot = false;
    [SerializeField] private LaneSlot neighbourSlot = null;
    [Space]
    [SerializeField] private ParticleSystem selectableVFX;

    private bool targeting;
    private bool selectable;
    private Chicken currentChicken;
    private RewardManager rewardManager;
    private ConsumableManager consumableManager;

    public bool HasLivingChicken => currentChicken != null && currentChicken.HealthModule.Health > 0;
    public Chicken Chicken => currentChicken;
    public bool Locked { get; set; } = true;
    

    private void Awake()
    {
        var chicken = GetComponentInChildren<Chicken>();
        
        if(chicken != null)
            ReceiveChicken(chicken, false);
    }

    private void Start()
    {
        consumableManager = FractaManager.GetManager<ConsumableManager>();
        consumableManager.WaitingForChickenTarget.Enlist(ActivateTargeting);
        consumableManager.OnConsumableResultDone.Delist(DeactivateTargeting);
        
        rewardManager = FractaManager.GetManager<RewardManager>();
        
        rewardManager.OnChickenSelected.Enlist(SetSelectable);
        rewardManager.OnSelectionFinished.Enlist(SetUnselectable);
    }

    private void SetSelectable(ChickenData data)
    {
        if(currentChicken != null || Locked)
            return;
        
        selectable = true;
        selectableVFX.Play();
    }

    private void SetUnselectable()
    {
        selectable = false;
        selectableVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void ActivateTargeting()
    {
        targeting = true;
    }

    private void DeactivateTargeting(bool _)
    {
        targeting = false;
    }

    public void ReceiveChicken(Chicken chicken, bool doShift = true)
    {
        if(chicken == null)
            return;
        
        if (currentChicken != null)
        {
            currentChicken.HealthModule.OnDeath.Delist(CheckDeath);
        }
        
        currentChicken = chicken;
        currentChicken.transform.SetParent(transform);
        currentChicken.transform.localPosition = Vector3.zero;

        if (!isBackSlot)
        {
            if (doShift)
                currentChicken.Shift();
            else
                currentChicken.Shooting = true;
            
            currentChicken.Dropping = false;
        }
        else
        {
            currentChicken.Shooting = false;
            currentChicken.Dropping = true;
        }
        
        currentChicken.HealthModule.OnDeath.Enlist(CheckDeath);
        OnChickenChanged.Fire(currentChicken);
    }

    private void CheckDeath(GameObject obj)
    {
        if (!isBackSlot)
        {
            if (neighbourSlot.HasLivingChicken)
            {
                neighbourSlot.currentChicken.Shift();
            }
        }
    }

    public void ShiftChicken()
    {
        if(currentChicken)
            StartCoroutine(MoveChicken());
    }

    private IEnumerator MoveChicken()
    {
        var targetPos = isBackSlot ? Vector3.right : Vector3.left;
        targetPos *= 1.5f;
        var time = 0f;

        while (time < .5f)
        {
            var pos = Vector3.Lerp(Vector3.zero, targetPos, time / .5f);
            currentChicken.transform.localPosition = pos;
            
            time += Time.deltaTime;
            yield return null;
        }
        
        currentChicken.transform.localPosition = targetPos;

        yield return null;
        OnShiftDone.Fire();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (targeting)
        {
            consumableManager.ChickenTarget = currentChicken;
        }

        if (selectable)
        {
            var chicken = Instantiate(rewardManager.selectedChicken.prefab, transform.position, Quaternion.identity);
            ReceiveChicken(chicken, false);

            rewardManager.FinishChickenReward();
        }
    }
}
