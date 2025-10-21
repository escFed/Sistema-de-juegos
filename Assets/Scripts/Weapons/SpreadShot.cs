using UnityEngine;

public class SpreadShot : IShoot
{
    public void Shoot(Transform firePoint, GameObject bulletPrefab)
    {
        int pellets = 5;
        float spreadAngle = 15f;

        for (int i = 0; i < pellets; i++)
        {
            float angle = -spreadAngle * 0.5f + (spreadAngle / (pellets - 1)) * i;
            Quaternion rot = firePoint.rotation * Quaternion.Euler(0, 0, angle);

            GameObject bullet = Object.Instantiate(bulletPrefab, firePoint.position, rot);
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = rot * Vector2.up * 10f;
        }
    }
}

