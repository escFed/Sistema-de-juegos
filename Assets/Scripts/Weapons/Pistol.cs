public class Pistol : Weapon
{
    protected override IShoot CreateShotStrategy()
    {
        return new SingleShot();
    }
}


