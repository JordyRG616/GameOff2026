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
    [Space]
    [SerializeField] private GameObject wonScreen;
    [SerializeField] private GameObject lostScreen;

    private ConsumableManager consumableManager;


    private void Start()
    {
        consumableManager = GetManager<ConsumableManager>();
        
        var enemyManager = GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Enlist(ShowButton);
        enemyManager.OnGameOver.Enlist(ShowEndScreen);
    }

    private void ShowEndScreen(bool won)
    {
        if(won)
            wonScreen.SetActive(true);
        else
            lostScreen.SetActive(true);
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