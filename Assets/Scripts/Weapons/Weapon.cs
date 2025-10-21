using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [Header("Weapon Data")]
    public string weaponName;
    public float fireRate = 0.2f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    protected IShoot shootStrategy;
    protected float lastShotTime;

    public virtual void Shoot()
    {
        if (Time.time - lastShotTime < fireRate)
            return;

        lastShotTime = Time.time;
        shootStrategy?.Shoot(firePoint, bulletPrefab);
    }
}


