using UnityEngine;

public class Pistol : Weapon
{
    private void Awake()
    {
        shootStrategy = new SingleShot();
        weaponName = "Pistol";
        fireRate = 0.4f;
    }

    public override void Shoot()
    {
        base.Shoot();
    }
}


