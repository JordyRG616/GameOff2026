using System;
using UnityEngine;

public class EggDrop : DropBase
{
    [SerializeField] private int value;
    [SerializeField] private float lifetime;
    
    private GameVariable<int> eggs;
    private float counter;
    

    private void Start()
    {
        eggs = GameVariables.GetVariable<int>("Eggs");
    }

    private void Update()
    {
        counter += Time.deltaTime;
        
        if(counter >= lifetime)
            gameObject.SetActive(false);
    }

    protected override void OnClick()
    {
        eggs.Value += value;
        gameObject.SetActive(false);
    }
}
