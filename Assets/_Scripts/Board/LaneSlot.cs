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

    private bool targeting;
    private Chicken currentChicken;
    private ConsumableManager consumableManager;

    public bool HasLivingChicken => currentChicken != null && currentChicken.HealthModule.Health > 0;
    public Chicken Chicken => currentChicken;
    

    private void Awake()
    {
        var chicken = GetComponentInChildren<Chicken>();
        
        ReceiveChicken(chicken, false);
    }

    private void Start()
    {
        consumableManager = FractaManager.GetManager<ConsumableManager>();
        consumableManager.WaitingForChickenTarget.Enlist(ActivateTargeting);
        consumableManager.OnConsumableResultDone.Delist(DeactivateTargeting);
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
    }
}
