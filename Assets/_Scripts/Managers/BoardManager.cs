using System;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : FractaManager
{
    [SerializeField] private HealthModule houseHealth;
    [Space]
    [SerializeField] private List<Lane> lanes;

    private EnemyManager enemyManager;
    
    
    private void Start()
    {
        var inputManager = GetManager<InputManager>();
        inputManager.OnLaneShift.Enlist(ShiftLane);

        enemyManager = GetManager<EnemyManager>();
        enemyManager.OnWaveEnded.Enlist(UnlockSecondLanes);

        houseHealth.OnDeath.Enlist(EndGame);
        
        lanes[0].Unlock();
        lanes[1].Unlock();
    }

    private void EndGame(GameObject obj)
    {
        enemyManager.Stop();
    }

    private void UnlockSecondLanes()
    {
        lanes[2].Unlock();
        lanes[3].Unlock();
        
        enemyManager.OnWaveEnded.Delist(UnlockSecondLanes);
        enemyManager.OnWaveEnded.Enlist(UnlockLastLane);
    }

    private void UnlockLastLane()
    {
        lanes[4].Unlock();
        enemyManager.OnWaveEnded.Delist(UnlockLastLane);
    }

    private void ShiftLane(int laneIndex)
    {
        var lane = lanes[laneIndex];
        lane.DoShift();
    }

    public Lane GetLane(int laneIndex)
    {
        return lanes[laneIndex];
    }
}
