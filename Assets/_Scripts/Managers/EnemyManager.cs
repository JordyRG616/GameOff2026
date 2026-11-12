using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyManager : FractaManager
{
    [SerializeField] private float spawnTime = 10f;
    [Space]
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private List<EnemyBatch> batches;
    [SerializeField] private List<float> laneHeights;

    private int batchIndex = 0;
    private EnemyBatch currentBatch;

    private int spawnedEnemies = 0;
    private int killedEnemies = 0;
    
    private List<Enemy> allEnemies = new();
    private Queue<Enemy> inactiveEnemies = new();

    public List<Enemy> activeEnemies => allEnemies.FindAll(x => x.isActiveAndEnabled);
    
    
    private void Start()
    {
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
            
            if(spawnedEnemies == currentBatch.enemyAmount)
                yield break;
            
            yield return new WaitForSeconds(spawnTime);
        }
    }

    private void SpawnEnemy()
    {
        var pos = transform.position;
        pos.y = laneHeights.GetRandom();

        Enemy enemy;
        
        if (inactiveEnemies.Count > 0)
        {
            enemy = inactiveEnemies.Dequeue();
            enemy.transform.position = pos;
            enemy.gameObject.SetActive(true);
        }
        else
        {
            enemy = Instantiate(enemyPrefab, pos, enemyPrefab.transform.rotation);
            allEnemies.Add(enemy);
            enemy.HealthModule.OnDeath.Enlist(ReturnEnemy);
        }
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
        }
    }

    public Enemy GetRandomEnemy()
    {
        return activeEnemies.GetRandom();
    }
}

[System.Serializable]
public struct EnemyBatch
{
    public int enemyAmount;
    public float spawnTime;
    public bool last;
}