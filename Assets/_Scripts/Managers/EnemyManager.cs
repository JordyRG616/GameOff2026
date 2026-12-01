using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyManager : FractaManager
{
    public Signal OnWaveEnded = new();
    public Signal<bool> OnGameOver = new();
    
    [SerializeField] private float spawnTime = 10f;
    [Space]
    [SerializeField] private List<Wave> waves;
    [SerializeField] private List<float> laneHeights;

    private int batchIndex = 0;
    private int waveIndex = 0;
    private EnemyBatch currentBatch;
    private Wave currentWave;

    private int spawnedEnemies = 0;
    private int waveEnemyCount = 0;
    private int killedEnemies = 0;
    public int unlockedLanes = 0;

    private RewardManager rewardManager;
    private UIManager uiManager;
    
    private List<Enemy> allEnemies = new();
    private List<EnemyBatch> batches = new();
    private Queue<Enemy> inactiveEnemies = new();

    public List<Enemy> activeEnemies => allEnemies.FindAll(x => x.isActiveAndEnabled);
    public bool OnWave { get; private set; }


    private void Start()
    {
        rewardManager = GetManager<RewardManager>();
        uiManager = GetManager<UIManager>();
    }

    public void StartNextWave()
    {
        if (unlockedLanes < 5)
        {
            unlockedLanes += 2;
            unlockedLanes = Mathf.Min(5, unlockedLanes);
        }

        if (waveIndex >= waves.Count)
        {
            OnGameOver.Fire(true);
            return;
        }
        
        uiManager.SetWaveProgress(0);
        currentWave = waves[waveIndex];
        
        waveIndex++;
        waveEnemyCount = 0;
        batchIndex = 0;
        
        batches = currentWave.batches;
        OnWave = true;
        
        StartNextBatch();
        StartCoroutine(SpawnEnemies());
    }

    private void StartNextBatch()
    {
        spawnedEnemies = 0;
        killedEnemies = 0;
        
        currentBatch = batches[batchIndex];
        spawnTime = currentBatch.spawnTime;
        batchIndex++;
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            SpawnEnemy();
            
            spawnedEnemies++;
            waveEnemyCount++;
            uiManager.SetWaveProgress((float)waveEnemyCount / currentWave.TotalEnemies);
            
            if(spawnedEnemies == currentBatch.enemyAmount)
                yield break;
            
            yield return new WaitForSeconds(spawnTime);
        }
    }

    private void SpawnEnemy()
    {
        var pos = transform.position;
        var rdmIndex = Random.Range(0, unlockedLanes);
        pos.y = laneHeights[rdmIndex];

        Enemy enemy;
        
        if (inactiveEnemies.Count > 0)
        {
            enemy = inactiveEnemies.Dequeue();
            enemy.transform.position = pos;
            enemy.gameObject.SetActive(true);
        }
        else
        {
            var enemyPrefab = currentBatch.enemies.GetRandom();
            enemy = Instantiate(enemyPrefab, pos, enemyPrefab.transform.rotation);
            allEnemies.Add(enemy);
            enemy.HealthModule.OnDeath.Enlist(ReturnEnemy);
        }
        
        enemy.SetLane(rdmIndex);
    }

    public int GetEnemiesInLane(int laneIndex)
    {
        var height = laneHeights[laneIndex];
        
        var enemiesInLane = activeEnemies.FindAll(x => Mathf.Approximately(x.transform.position.y, height));
        
        return enemiesInLane.Count;
    }

    public Enemy GetEnemyInFullestLane(out int laneIndex)
    {
        var amount = 0;
        laneIndex = -1;

        for (int i = 0; i < laneHeights.Count; i++)
        {
            var enemies = GetEnemiesInLane(i);

            if (enemies > amount)
            {
                laneIndex = i;
            }
        }
        
        if(laneIndex < 0)
            return null;
        
        var height = laneHeights[laneIndex];
        var enemiesInLane = activeEnemies.FindAll(x => Mathf.Approximately(x.transform.position.y, height));
        return enemiesInLane.GetRandom();
    }

    public void SwitchEnemy(Enemy enemy, int laneIndex)
    {
        var direction = Random.value > 0.5f ? -1 : 1;
        
        var newIndex = laneIndex + direction;

        if (newIndex < 0)
            newIndex = 1;
        
        if(newIndex == laneHeights.Count)
            newIndex = activeEnemies.Count - 1;
        
        var targetHeight = laneHeights[newIndex];
        StartCoroutine(DoEnemySwitch(enemy.transform, targetHeight));
    }

    private IEnumerator DoEnemySwitch(Transform enemy, float targetHeight)
    {
        var time = 0f;
        var origin = enemy.position.y;

        while (time <= 1)
        {
            time += Time.deltaTime;
            
            var y = Mathf.Lerp(origin, targetHeight, time);
            var pos = enemy.position;
            pos.y = y;
            enemy.position = pos;
            
            yield return null;
        }
        
        var finalPos = enemy.position;
        finalPos.y = targetHeight;
        enemy.position = finalPos;
    }

    private void ReturnEnemy(GameObject obj)
    {
        var enemy = obj.GetComponent<Enemy>();
        inactiveEnemies.Enqueue(enemy);
        obj.SetActive(false);
        
        killedEnemies++;

        if (killedEnemies == currentBatch.enemyAmount)
        {
            if (!currentBatch.last)
            {
                StartNextBatch();
                StartCoroutine(SpawnEnemies());
            }
            else
            {
                DropWaveRewards();
                OnWaveEnded.Fire();
                OnWave = false;
            }
        }
    }

    private void DropWaveRewards()
    {
        rewardManager.DropRewards(currentWave.rewards);
    }

    public Enemy GetRandomEnemy()
    {
        return activeEnemies.GetRandom();
    }

    public void Stop()
    {
        StopAllCoroutines();
        OnGameOver.Fire(false);
    }
}

[System.Serializable]
public struct EnemyBatch
{
    public int enemyAmount;
    public float spawnTime;
    public bool last;
    [Space]
    public List<Enemy> enemies;
}

[System.Serializable]
public class Wave
{
    public List<EnemyBatch> batches;
    public List<DropBase> rewards;

    private int _enemyCount = -1;
    public int TotalEnemies
    {
        get
        {
            if (_enemyCount == -1)
            {
                var count = 0;
                foreach (var batch in batches)
                {
                    count += batch.enemyAmount;
                }
                
                _enemyCount = count;
            }

            return _enemyCount;
        }
    }
}