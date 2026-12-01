using System;
using System.Collections;
using UnityEngine;

public class ConsumableManager : FractaManager
{
    public Signal WaitingForChickenTarget = new();
    public Signal<bool> OnConsumableResultDone = new();
    
    public Chicken ChickenTarget = null;
    public int MaxConsumables;
    public bool usingConsumable = false;

    private UIManager uiManager;
    

    private void Start()
    {
        var inputManager = GetManager<InputManager>();
        inputManager.OnActionCancelled.Enlist(CancelConsumable);

        var enemyManager = GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Enlist(ClearConsumables);
        
        uiManager = GetManager<UIManager>();
    }

    public void InitiateConsumable(ConsumableData data)
    {
        if (data.target == ConsumableTarget.Chicken)
        {
            if (data.consumableType == ConsumableType.Bomb)
            {
                data.DropBomb();
                return;
            }
            
            StartCoroutine(DoChickenConsumable(data));
        }
    }

    private IEnumerator DoChickenConsumable(ConsumableData data)
    {
        usingConsumable = true;
        ChickenTarget = null;
        
        WaitingForChickenTarget.Fire();
        
        uiManager.ShowTooltip(data.tip);
        
        yield return new WaitUntil(() => ChickenTarget != null);

        data.ApplyToChicken(ChickenTarget);
        
        uiManager.ShowTooltip(null);
        
        OnConsumableResultDone.Fire(true);
        usingConsumable = false;
    }

    private void CancelConsumable()
    {
        if(!usingConsumable)
            return;
        
        StopAllCoroutines();
        OnConsumableResultDone.Fire(false);
        usingConsumable = false;
    }
    
    private void ClearConsumables()
    {
        var eggs = GameVariables.GetVariable<int>("Eggs");
        eggs.Value = 0;
    }

}
