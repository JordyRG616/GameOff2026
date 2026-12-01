using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConsumableCard : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI cost;
    
    private ConsumableData data;

    private ConsumableManager consumableManager;
    private GameVariable<int> eggs;


    private void Start()
    {
        eggs = GameVariables.GetVariable<int>("Eggs");
   
        consumableManager = FractaManager.GetManager<ConsumableManager>();
        var enemyManager = FractaManager.GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Enlist(DestroySelf);
    }

    private void DestroySelf()
    {
        var enemyManager = FractaManager.GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Delist(DestroySelf);

        Destroy(gameObject);
    }

    public void ReceiveData(ConsumableData data)
    {
        this.data = data;
        
        icon.sprite = data.icon;
        nameText.text = data.name;
        cost.text = data.cost.ToString();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eggs.Value <= data.cost)
            return;
        
        consumableManager.InitiateConsumable(data);
        consumableManager.OnConsumableResultDone.Enlist(CheckResult);
    }

    private void CheckResult(bool result)
    {
        consumableManager.OnConsumableResultDone.Delist(CheckResult);

        if (result)
        {
            DestroySelf();
            eggs.Value -= data.cost;
        }
    }
}

public enum ConsumableTarget
{
    Chicken,
    Enemy
}