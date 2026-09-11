public class MachineGun : Weapon
{
    protected override IShoot CreateShotStrategy()
    {
        return new SingleShot();
    }
}


