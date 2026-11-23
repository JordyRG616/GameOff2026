using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : FractaManager
{
    public Signal<int> OnLaneShift = new();
    public Signal OnActionConfirmed = new();
    public Signal OnActionCancelled = new();
    
    private PlayerActions actions;

    private InputAction laneShift;
    private InputAction confirmAction;
    private InputAction cancelAction;

    
    protected override void Awake()
    {
        base.Awake();

        actions = new PlayerActions();

        laneShift = actions.Board.ShiftLane;
        laneShift.Enable();
        laneShift.performed += FireLaneShift;

        confirmAction = actions.Board.ConfirmAction;
        confirmAction.Enable();
        confirmAction.performed += FireConfirm;
        
        cancelAction = actions.Board.CancelAction;
        cancelAction.Enable();
        cancelAction.performed += FireCancel;
    }

    private void FireConfirm(InputAction.CallbackContext obj)
    {
        OnActionConfirmed.Fire();
    }

    private void FireCancel(InputAction.CallbackContext _)
    {
        OnActionCancelled.Fire();
    }

    private void FireLaneShift(InputAction.CallbackContext context)
    {
        var index = Mathf.RoundToInt(context.ReadValue<float>());
        
        OnLaneShift.Fire(index);
    }
}
