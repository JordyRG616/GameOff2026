using System;
using TMPro;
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
    [SerializeField] private TextMeshProUGUI consumableTip;
    [SerializeField] private TextMeshProUGUI round;
    [Space]
    [SerializeField] private GameObject wonScreen;
    [SerializeField] private GameObject lostScreen;

    private ConsumableManager consumableManager;
    private int roundIndex = 1;


    private void Start()
    {
        consumableManager = GetManager<ConsumableManager>();
        
        var enemyManager = GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Enlist(ShowButton);
        enemyManager.OnGameOver.Enlist(ShowEndScreen);
        
        round.text = $"Round {roundIndex}/5";
    }

    private void ShowEndScreen(bool won)
    {
        if(won)
            wonScreen.SetActive(true);
        else
            lostScreen.SetActive(true);
    }

    public async void ShowButton()
    {
        var count = 10;

        while (count > 0)
        {
            await Awaitable.EndOfFrameAsync(Application.exitCancellationToken);
            count = FindObjectsByType<Cage>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
        }
        
        nextWaveButton.SetActive(true);
        
        roundIndex++;
        round.text = $"Round {roundIndex}/5";
    }

    public void ShowTooltip(string tip)
    {
        if (tip == null)
        {
            consumableTip.text = "";
            consumableTip.transform.parent.gameObject.SetActive(false);
            return;
        }
        
        consumableTip.text = tip;
        consumableTip.transform.parent.gameObject.SetActive(true);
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