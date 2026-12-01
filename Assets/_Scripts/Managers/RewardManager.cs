using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RewardManager : FractaManager
{
    public Signal<ChickenData> OnChickenSelected = new();
    public Signal OnSelectionFinished = new();
    
    [SerializeField] private List<ChickenData> chickens = new();
    [Space]
    [SerializeField] private CanvasGroup button;
    [SerializeField] private Vector2 dropPosition;
    [SerializeField] private List<ChickenBox> chickenBoxes = new();

    private CanvasGroup canvasGroup;
    public ChickenData selectedChicken;


    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Open()
    {
        Roll();
        
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
    }

    public void Roll()
    {
        var list =  new List<ChickenData>(chickens);

        for (int i = 0; i < chickenBoxes.Count; i++)
        {
            var data = list.GetRandom();
            list.Remove(data);
            chickenBoxes[i].ReceiveData(data);
        }
    }

    public void SetSelectedChicken(ChickenData chicken)
    {
        chickenBoxes.ForEach(box => box.SetSelected(false));
        
        selectedChicken = chicken;

        if (selectedChicken != null)
        {
            button.alpha = 1;
            button.blocksRaycasts = true;
        }
        else
        {
            button.alpha = 0.5f;
            button.blocksRaycasts = false;
        }
    }

    public void ChoseChicken()
    {
        OnChickenSelected.Fire(selectedChicken);
        
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
    }

    public void FinishChickenReward()
    {
        OnSelectionFinished.Fire();
        
        chickenBoxes.ForEach(box => box.SetSelected(false));
        selectedChicken = null;
        button.alpha = 0.5f;
        button.blocksRaycasts = false;
    }

    public void DropRewards(List<DropBase> currentWaveRewards)
    {
        foreach (var reward in currentWaveRewards)
        {
            var rdm = Random.insideUnitCircle.normalized;
            Instantiate(reward, dropPosition + rdm, Quaternion.identity);
        }
    }
}
