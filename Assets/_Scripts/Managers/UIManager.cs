using System;
using UnityEngine;

public class UIManager : FractaManager
{
    [SerializeField] private Transform consumableHolder;
    [SerializeField] private ConsumableCard cardModel;

    private ConsumableManager consumableManager;


    private void Start()
    {
        consumableManager = GetManager<ConsumableManager>();
    }

    public void CreateConsumable(ConsumableData data)
    {
        if(consumableHolder.childCount >= consumableManager.MaxConsumables)
            return;
        
        var card = Instantiate(cardModel, consumableHolder);
        card.ReceiveData(data);
    }
}