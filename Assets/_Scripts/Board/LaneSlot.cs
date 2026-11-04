using System;
using System.Collections;
using UnityEngine;

public class LaneSlot : MonoBehaviour
{
    public Signal OnShiftDone = new Signal();
    
    [SerializeField] private bool isBackSlot = false;
    
    private Chicken currentChicken;

    public bool HasChicken => currentChicken != null;
    public Chicken GetChicken => currentChicken;
    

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

        while (time < 1)
        {
            var pos = Vector3.Lerp(Vector3.zero, targetPos, time);
            currentChicken.transform.localPosition = pos;
            
            time += Time.deltaTime;
            yield return null;
        }
        
        currentChicken.transform.localPosition = targetPos;

        yield return null;
        OnShiftDone.Fire();
    }
}
