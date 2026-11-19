using System;
using UnityEngine;

public class EconomyManager : FractaManager
{
    private GameVariable<int> eggs;


    private void Start()
    {
        eggs = GameVariables.GetVariable<int>("Eggs");
    }
}
