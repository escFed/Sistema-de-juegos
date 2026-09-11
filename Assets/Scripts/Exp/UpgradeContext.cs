public class UpgradeContext
{
    public UpgradeContext(PlayerStats playerStats, PlayerHealth playerHealth, WeaponManager weaponManager)
    {
        PlayerStats = playerStats;
        PlayerHealth = playerHealth;
        WeaponManager = weaponManager;
    }

    public PlayerStats PlayerStats { get; }
    public PlayerHealth PlayerHealth { get; }
    public WeaponManager WeaponManager { get; }
}
