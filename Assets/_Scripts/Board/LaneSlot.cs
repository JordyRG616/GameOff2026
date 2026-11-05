using System;
using System.Collections;
using UnityEngine;

public class LaneSlot : MonoBehaviour
{
    public Signal OnShiftDone = new Signal();
    public Signal<Chicken> OnChickenChanged = new();
    
    [SerializeField] private bool isBackSlot = false;
    
    private Chicken currentChicken;

    public bool HasLivingChicken => currentChicken != null && currentChicken.HealthModule.Health > 0;
    public Chicken Chicken => currentChicken;
    

    private void Start()
    {
        var chicken = GetComponentInChildren<Chicken>();
        
        ReceiveChicken(chicken);
    }

    public void ReceiveChicken(Chicken chicken)
    {
        currentChicken = chicken;
        currentChicken.transform.SetParent(transform);
        currentChicken.transform.localPosition = Vector3.zero;
        
        chicken.Shooting = !isBackSlot;
        
        OnChickenChanged.Fire(currentChicken);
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
}
