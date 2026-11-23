using System;
using System.Collections;
using UnityEngine;

public class Lane : MonoBehaviour
{
    [SerializeField] private LaneSlot frontSlot;
    [SerializeField] private LaneSlot backSlot;
    [SerializeField] private float shiftCooldown = 5;

    private bool shifting;

    private void Start()
    {
        frontSlot.OnShiftDone.Enlist(FinishShift);
    }

    private void FinishShift()
    {
        var frontChicken = frontSlot.Chicken;
        var backChicken = backSlot.Chicken;
        
        frontSlot.ReceiveChicken(backChicken);
        backSlot.ReceiveChicken(frontChicken);
        
        StartCoroutine(DoCooldown());
    }

    public void DoShift()
    {
        if(!frontSlot.HasLivingChicken || !backSlot.HasLivingChicken || shifting)
            return;
        
        frontSlot.ShiftChicken();
        backSlot.ShiftChicken();

        shifting = true;
    }

    private IEnumerator DoCooldown()
    {
        yield return new WaitForSeconds(shiftCooldown);
        
        shifting = false;
    }
}
