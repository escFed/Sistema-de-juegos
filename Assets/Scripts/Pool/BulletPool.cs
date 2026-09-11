using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance;

    [Header("Prefab")]
    public GameObject bulletPrefab;

    [Header("Pool Settings")]
    public int initialPoolSize = 20;

    private Queue<Bullet> pool = new Queue<Bullet>();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < initialPoolSize; i++)
            CreateNewBullet();
    }

    private Bullet CreateNewBullet()
    {
        GameObject obj = Instantiate(bulletPrefab, transform);
        Bullet bullet = obj.GetComponent<Bullet>();
        bullet.Init(this);
        bullet.OnDespawn();

        pool.Enqueue(bullet);
        return bullet;
    }

    public Bullet GetBullet(BulletType type, float damageMultiplier = 1f)
    {
        if (pool.Count == 0)
            CreateNewBullet();

        Bullet b = pool.Dequeue();
        b.ApplyType(type, damageMultiplier);
        b.OnSpawn();
        return b;
    }


    public void ReturnToPool(Bullet bullet)
    {
        bullet.OnDespawn();
        pool.Enqueue(bullet);
    }

    public void ResetPool()
    {
        foreach (var bullet in pool)
        {
            if (bullet != null)
                Destroy(bullet.gameObject);
        }

        pool.Clear();

        for (int i = 0; i < initialPoolSize; i++)
            CreateNewBullet();
    }
}

