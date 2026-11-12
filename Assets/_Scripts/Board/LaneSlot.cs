using System;
using System.Collections;
using UnityEngine;

public class LaneSlot : MonoBehaviour
{
    public Signal OnShiftDone = new Signal();
    public Signal<Chicken> OnChickenChanged = new();
    
    [SerializeField] private bool isBackSlot = false;
    [SerializeField] private LaneSlot neighbourSlot = null;
    
    private Chicken currentChicken;

    public bool HasLivingChicken => currentChicken != null && currentChicken.HealthModule.Health > 0;
    public Chicken Chicken => currentChicken;
    

    private void Awake()
    {
        var chicken = GetComponentInChildren<Chicken>();
        
        ReceiveChicken(chicken, false);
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
        }
        else
        {
            currentChicken.Shooting = false;
            currentChicken.ApplyPassive(neighbourSlot.currentChicken);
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
        if (isBackSlot)
        {
            currentChicken.RemovePassive(neighbourSlot.currentChicken);
        }
        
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
}
