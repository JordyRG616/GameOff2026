using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : FractaManager
{
    [SerializeField] private SignalRack inputSignalRack;

    private PlayerActions actions;
    
    private InputAction laneOneShift;
    private InputAction laneTwoShift;
    private InputAction laneThreeShift;
    private InputAction laneFourShift;
    private InputAction laneFiveShift;


    protected override void Awake()
    {
        base.Awake();

        actions = new PlayerActions();

        InitializeShift();
        EnlistToSignalRack();
    }

    private void InitializeShift()
    {
        laneOneShift = actions.Board.LaneOne;
        laneOneShift.Enable();
        
        laneTwoShift = actions.Board.LaneTwo;
        laneTwoShift.Enable();
        
        laneThreeShift = actions.Board.LaneThree;
        laneThreeShift.Enable();
        
        laneFourShift = actions.Board.LaneFour;
        laneFourShift.Enable();
        
        laneFiveShift = actions.Board.LaneFive;
        laneFiveShift.Enable();
    }

    private void EnlistToSignalRack()
    {
        var shiftSignal = inputSignalRack.AddSignal<int>("ShiftLane");
        
        laneOneShift.performed += _ => shiftSignal.Fire(0);
        laneTwoShift.performed += _ => shiftSignal.Fire(1);
        laneThreeShift.performed += _ => shiftSignal.Fire(2);
        laneFourShift.performed += _ => shiftSignal.Fire(3);
        laneFiveShift.performed += _ => shiftSignal.Fire(4);
    }
}
