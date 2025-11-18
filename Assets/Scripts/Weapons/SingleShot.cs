using UnityEngine;

public class SingleShot : IShoot
{
    public void Shoot(Transform firePoint, BulletType bulletType)
    {
        Bullet b = BulletPool.Instance.GetBullet(bulletType);
        b.transform.position = firePoint.position;
        b.transform.rotation = firePoint.rotation;

        b.Shoot(firePoint.up);
    }
}


