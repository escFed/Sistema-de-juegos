using UnityEngine;

public class Shotgun : Weapon
{
    private void Awake()
    {
        shootStrategy = new SpreadShot();
        weaponName = "Shotgun";
        fireRate = 1.0f;
    }

    public override void Shoot()
    {
        base.Shoot();
    }
}




