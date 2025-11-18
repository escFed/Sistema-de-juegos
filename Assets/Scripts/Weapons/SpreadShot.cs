using UnityEngine;

//public class SpreadShot : IShoot
//{
//    public void Shoot(Transform firePoint, BulletType bulletType)
//    {
//        int pellets = 5;
//        float spread = 15f;

//        for (int i = 0; i < pellets; i++)
//        {
//            float angle = -spread / 2 + (spread / (pellets - 1)) * i;

//            Quaternion rot = firePoint.rotation * Quaternion.Euler(0, 0, angle);

//            Bullet b = BulletPool.Instance.GetBullet(bulletType);
//            b.transform.position = firePoint.position;
//            b.transform.rotation = rot;

//            b.Shoot(rot * Vector2.up);
//        }
//    }
//}
public class SpreadShot : IShoot
{
    public void Shoot(Transform firePoint, BulletType bulletType)
    {
        int pellets = 5;
        float spread = 15f;

        for (int i = 0; i < pellets; i++)
        {
            float angle = -spread * 0.5f + (spread / (pellets - 1)) * i;

            Quaternion rot = firePoint.rotation * Quaternion.Euler(0, 0, angle);

            Bullet b = BulletPool.Instance.GetBullet(bulletType);
            b.transform.position = firePoint.position + firePoint.up * 0.1f;
            b.transform.rotation = rot;

            b.Shoot(rot * Vector2.up);
        }
    }
}

