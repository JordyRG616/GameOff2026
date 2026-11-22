using System.Collections;
using UnityEngine;

public class ConsumableManager : FractaManager
{
    public Signal WaitingForChickenTarget = new();
    public Signal<bool> OnConsumableResultDone = new();
    
    public Chicken ChickenTarget = null;
    public int MaxConsumables;

    public void InitiateConsumable(ConsumableData data)
    {
        if (data.target == ConsumableTarget.Chicken)
        {
            StartCoroutine(DoChickenConsumable(data));
        }
    }

    private IEnumerator DoChickenConsumable(ConsumableData data)
    {
        ChickenTarget = null;
        
        WaitingForChickenTarget.Fire();
        yield return new WaitUntil(() => ChickenTarget != null);
        
        data.ApplyToChicken(ChickenTarget);
        OnConsumableResultDone.Fire(true);
    }
}
