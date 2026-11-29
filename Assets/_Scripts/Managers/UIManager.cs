using System;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : FractaManager
{
    [SerializeField] private Transform consumableHolder;
    [SerializeField] private ConsumableCard cardModel;
    [Space]
    [SerializeField] private GameObject nextWaveButton;
    [SerializeField] private Image waveProgress;

    private ConsumableManager consumableManager;


    private void Start()
    {
        consumableManager = GetManager<ConsumableManager>();
        
        var enemyManager = GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Enlist(ShowButton);
    }

    private void ShowButton()
    {
        nextWaveButton.SetActive(true);
    }

    public void SetWaveProgress(float value)
    {
        waveProgress.fillAmount = value;
    }

    public void CreateConsumable(ConsumableData data)
    {
        if(consumableHolder.childCount >= consumableManager.MaxConsumables)
            return;
        
        var card = Instantiate(cardModel, consumableHolder);
        card.ReceiveData(data);
    }
}