using UnityEngine;

public interface IShoot
{
    void Shoot(Transform firePoint, BulletType bulletType, float damageMultiplier);
}



