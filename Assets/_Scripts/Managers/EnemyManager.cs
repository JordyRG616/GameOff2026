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
        var enemy = Instantiate(enemyPrefab, pos, enemyPrefab.transform.rotation);
    }
}
