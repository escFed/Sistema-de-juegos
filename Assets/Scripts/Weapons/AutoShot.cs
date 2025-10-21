using UnityEngine;

public class AutoShot : IShoot
{
    public void Shoot(Transform firePoint, GameObject bulletPrefab)
    {
        GameObject bullet = Object.Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = firePoint.up * 18f;
    }
}

