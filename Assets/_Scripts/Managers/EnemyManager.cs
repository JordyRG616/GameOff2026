using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private float spawnTime = 10f;
    [Space]
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private List<float> laneHeights;

    private Queue<Enemy> inactiveEnemies = new();
    
    
    private void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            SpawnEnemy();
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
            enemy.HealthModule.OnDeath.Enlist(ReturnEnemy);
        }
    }

    private void ReturnEnemy(GameObject obj)
    {
        var enemy = obj.GetComponent<Enemy>();
        inactiveEnemies.Enqueue(enemy);
        obj.SetActive(false);
    }
}
