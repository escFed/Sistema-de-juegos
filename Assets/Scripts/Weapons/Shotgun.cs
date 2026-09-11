public class Shotgun : Weapon
{
    protected override IShoot CreateShotStrategy()
    {
        return new SpreadShot();
    }
}




