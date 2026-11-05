using System;
using UnityEngine;

public class Lane : MonoBehaviour
{
    [SerializeField] private LaneSlot frontSlot;
    [SerializeField] private LaneSlot backSlot;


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
    }

    public void DoShift()
    {
        if(!frontSlot.HasLivingChicken || !backSlot.HasLivingChicken)
            return;
        
        frontSlot.ShiftChicken();
        backSlot.ShiftChicken();
    }
}
