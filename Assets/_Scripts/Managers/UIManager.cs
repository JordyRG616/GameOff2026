using UnityEngine;

public class UIManager : FractaManager
{
    [SerializeField] private Transform consumableHolder;
    [SerializeField] private ConsumableCard cardModel;


    public void CreateConsumable(ConsumableData data)
    {
        var card = Instantiate(cardModel, consumableHolder);
    }
}