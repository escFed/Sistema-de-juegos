using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public List<EnemyType> enemyTypes;
    public int enemiesPerWave = 5;
    public float spawnInterval = 1.5f;
    public float waveDelay = 3f;
    public int totalWaves = 3;

    [Header("Spawn Area")]
    public Transform[] spawnPoints;

    private EnemyFactory factory;
    private List<Enemy> aliveEnemies = new List<Enemy>();

    private int currentWave = 0;

    private void Start()
    {
        factory = new EnemyFactory();
        StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        for (int wave = 0; wave < totalWaves; wave++)
        {
            currentWave = wave + 1;
            Debug.Log($"[Spawner] Oleada {currentWave}/{totalWaves}");

            for (int i = 0; i < enemiesPerWave; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(spawnInterval);
            }

            yield return new WaitUntil(() => aliveEnemies.Count == 0);
            yield return new WaitForSeconds(waveDelay);
        }

        Debug.Log("[Spawner] Todas las oleadas completadas");
        GameManager.Instance.ChangeState(GameManager.GameState.Win);
    }

    private void SpawnEnemy()
    {
        EnemyType type = enemyTypes[Random.Range(0, enemyTypes.Count)];
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Enemy enemy = factory.CreateEnemy(type, point.position);
        if (enemy != null)
        {
            aliveEnemies.Add(enemy);

            enemy.GetComponent<EnemyHealth>().OnDeath += (h) =>
            {
                aliveEnemies.Remove(enemy);
            };
        }
    }


    //private void OnEnemyDeath(Enemy enemy)
    //{
    //    aliveEnemies.Remove(enemy);
    //}
}



