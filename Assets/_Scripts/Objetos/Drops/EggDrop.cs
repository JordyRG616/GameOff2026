using System;
using UnityEngine;

public class EggDrop : DropBase
{
    [SerializeField] private int value;
    
    private GameVariable<int> eggs;


    private void Start()
    {
        eggs = GameVariables.GetVariable<int>("Eggs");
    }

    protected override void OnClick()
    {
        eggs.Value += value;
        gameObject.SetActive(false);
    }
}
