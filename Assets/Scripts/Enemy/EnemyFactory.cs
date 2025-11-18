using UnityEngine;

public class EnemyFactory
{
    public Enemy CreateEnemy(EnemyType type, Vector3 position)
    {
        if (type == null || type.prefab == null)
        {
            Debug.LogError("[EnemyFactory] Tipo de enemigo o prefab no asignado.");
            return null;
        }

        GameObject obj = Object.Instantiate(type.prefab, position, Quaternion.identity);

        Enemy enemy = obj.GetComponent<Enemy>();
        EnemyHealth health = obj.GetComponent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.typeData = type;
            health.typeData = type;
        }

        return enemy;
    }
}

