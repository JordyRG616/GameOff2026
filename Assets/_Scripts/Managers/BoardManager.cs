using System;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : FractaManager
{
    [SerializeField] private SignalRack inputSignalRack;
    [SerializeField] private List<Lane> lanes;


    private void Start()
    {
        var shiftSignal = inputSignalRack.GetSignal<int>("ShiftLane");
        shiftSignal.Enlist(ShiftLane);
    }

    private void ShiftLane(int laneIndex)
    {
        Debug.Log($"Shifting lane {laneIndex}");
        // var lane = lanes[laneIndex];
        // lane.DoShift();
    }
}
