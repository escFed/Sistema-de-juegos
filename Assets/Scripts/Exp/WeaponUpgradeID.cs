using UnityEngine;

[CreateAssetMenu(fileName = "WeaponUpgrade", menuName = "Progression/Weapon Upgrade")]
public class WeaponUpgradeID : UpgradeID
{
    [SerializeField] private WeaponUpgradeStat stat;

    public override bool CanApply(UpgradeContext context)
    {
        return base.CanApply(context) && context.WeaponManager != null;
    }

    public override void Apply(UpgradeContext context)
    {
        switch (stat)
        {
            case WeaponUpgradeStat.Damage:
                context.WeaponManager.IncreaseDamage(Value);
                break;
            case WeaponUpgradeStat.FireInterval:
                context.WeaponManager.ReduceFireInterval(Value);
                break;
            case WeaponUpgradeStat.MagazineSize:
                context.WeaponManager.IncreaseMagazineSize(Mathf.RoundToInt(Value));
                break;
        }
    }
}
