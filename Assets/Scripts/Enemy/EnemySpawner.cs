using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [SerializeField] private List<EnemyType> enemyTypes = new List<EnemyType>();
    [SerializeField, Min(1)] private int enemiesPerWave = 5;
    [SerializeField, Min(0.01f)] private float spawnInterval = 1.5f;
    [SerializeField, Min(1f)] private float survivalDuration = 10f;

    [Header("Spawn Area")]
    [SerializeField] private Transform[] spawnPoints;

    private EnemyFactory factory;

    private void Start()
    {
        if (!HasValidConfiguration())
        {
            enabled = false;
            return;
        }

        factory = new EnemyFactory();
        StartCoroutine(RunSurvivalWaves());
    }

    private IEnumerator RunSurvivalWaves()
    {
        float endTime = Time.time + survivalDuration;
        int currentWave = 0;

        while (Time.time < endTime)
        {
            currentWave++;
            Debug.Log($"[Spawner] Oleada {currentWave}");

            for (int i = 0; i < enemiesPerWave && Time.time < endTime; i++)
            {
                SpawnEnemy();

                float remainingTime = endTime - Time.time;
                if (remainingTime > 0f)
                {
                    yield return new WaitForSeconds(Mathf.Min(spawnInterval, remainingTime));
                }
            }
        }

        Debug.Log($"[Spawner] Supervivencia completada tras {survivalDuration} segundos");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CompleteCurrentStage();
        }
        else
        {
            Debug.LogError("[Spawner] No se encontró un GameManager para completar el nivel.", this);
        }
    }

    private void SpawnEnemy()
    {
        EnemyType type = enemyTypes[Random.Range(0, enemyTypes.Count)];
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        factory.CreateEnemy(type, point.position);
    }

    private bool HasValidConfiguration()
    {
        if (enemyTypes == null || enemyTypes.Count == 0)
        {
            Debug.LogError("[Spawner] Se requiere al menos un tipo de enemigo.", this);
            return false;
        }

        for (int i = 0; i < enemyTypes.Count; i++)
        {
            if (enemyTypes[i] == null)
            {
                Debug.LogError($"[Spawner] El tipo de enemigo en el índice {i} no está asignado.", this);
                return false;
            }
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("[Spawner] Se requiere al menos un punto de aparición.", this);
            return false;
        }

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null)
            {
                Debug.LogError($"[Spawner] El punto de aparición en el índice {i} no está asignado.", this);
                return false;
            }
        }

        return true;
    }
}
