using UnityEngine;

public class MachineGun : Weapon
{
    private void Awake()
    {
        shootStrategy = new AutoShot();
        weaponName = "Machine Gun";
        fireRate = 0.1f;
    }

    public override void Shoot()
    {
        base.Shoot();
    }
}


