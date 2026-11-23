using System;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : FractaManager
{
    [SerializeField] private List<Lane> lanes;
    

    private void Start()
    {
        var inputManager = GetManager<InputManager>();
        inputManager.OnLaneShift.Enlist(ShiftLane);
    }

    private void ShiftLane(int laneIndex)
    {
        var lane = lanes[laneIndex];
        lane.DoShift();
    }
}
