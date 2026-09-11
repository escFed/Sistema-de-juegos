using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/Enemy Type")]
public class EnemyType : ScriptableObject
{
    [Header("Base Stats")]
    public string enemyName;
    public float maxHealth = 50f;
    public float moveSpeed = 2f;
    public int damage = 10;
    public int scoreValue = 100;
    public int experienceReward = 25;
    public ExperienceCount experienceCount;

    [Header("Visual")]
    public GameObject prefab;
}

