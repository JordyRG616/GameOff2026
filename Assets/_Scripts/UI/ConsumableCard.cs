using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ConsumableCard : MonoBehaviour, IPointerClickHandler
{
    private ConsumableData data;

    private ConsumableManager consumableManager;
    private GameVariable<int> eggs;


    private void Start()
    {
        eggs = GameVariables.GetVariable<int>("Eggs");
   
        consumableManager = FractaManager.GetManager<ConsumableManager>();
    }

    public void ReceiveData(ConsumableData data)
    {
        this.data = data;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eggs.Value <= data.cost)
            return;
        
        eggs.Value -= data.cost;
        consumableManager.InitiateConsumable(data);
        consumableManager.OnConsumableResultDone.Enlist(CheckResult);
    }

    private void CheckResult(bool result)
    {
        consumableManager.OnConsumableResultDone.Delist(CheckResult);

        if (result)
        {
            gameObject.SetActive(false);
        }
    }
}

public enum ConsumableTarget
{
    Chicken,
    Enemy
}