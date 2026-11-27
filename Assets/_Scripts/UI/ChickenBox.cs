using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChickenBox : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image portrait;
    [Space]
    [SerializeField] private Image background;
    [SerializeField] private Color unselectedColor;
    [SerializeField] private Color selectedColor;
    [Space]
    [SerializeField] private TextMeshProUGUI baseDescription;
    [SerializeField] private TextMeshProUGUI shiftDescription;
    [SerializeField] private TextMeshProUGUI resourceDescription;

    private ChickenData storedData;
    private RewardManager rewardManager;
    private bool isSelected;

    private void Start()
    {
        rewardManager = FractaManager.GetManager<RewardManager>();
    }

    public void ReceiveData(ChickenData data)
    {
        portrait.sprite = data.portrait;
        
        baseDescription.text = data.baseDescription;
        shiftDescription.text = data.shiftDescription;
        resourceDescription.text = data.resourceDescription;
        
        storedData = data;
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (isSelected)
        {
            rewardManager.SetSelectedChicken(null);
        }
        else
        {
            rewardManager.SetSelectedChicken(storedData);
            SetSelected(true);
        }
    }

    public void SetSelected(bool selected)
    {
        background.color = selected ? selectedColor : unselectedColor;
        isSelected = selected;
    }
}
