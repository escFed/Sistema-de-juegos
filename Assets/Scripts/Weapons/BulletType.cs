using UnityEngine;

[CreateAssetMenu(fileName = "BulletType", menuName = "Game/Bullet Type")]
public class BulletType : ScriptableObject
{
    [Header("Stats")]
    public float speed = 12f;
    public float damage = 25f;
    public float lifetime = 2f;

    [Header("Visual")]
    public Sprite sprite;

    [Header("FX")]
    public GameObject hitEffectPrefab;
}

