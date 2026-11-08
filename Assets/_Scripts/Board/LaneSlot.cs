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
    

    private void Start()
    {
        var chicken = GetComponentInChildren<Chicken>();
        
        ReceiveChicken(chicken, false);
    }

    public void ReceiveChicken(Chicken chicken, bool doShift = true)
    {
        currentChicken = chicken;
        currentChicken.transform.SetParent(transform);
        currentChicken.transform.localPosition = Vector3.zero;

        if (!isBackSlot && doShift)
        {
            currentChicken.Shift();
        }
        else
        {
            currentChicken.ApplyPassive(neighbourSlot.currentChicken);
        }
        
        OnChickenChanged.Fire(currentChicken);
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
