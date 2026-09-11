using UnityEngine;

public class SingleShot : IShoot
{
    public void Shoot(Transform firePoint, BulletType bulletType, float damageMultiplier)
    {
        Bullet bullet = BulletPool.Instance.GetBullet(bulletType, damageMultiplier);
        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;

        bullet.Shoot(firePoint.up);
    }
}


