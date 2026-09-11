using UnityEngine;

[CreateAssetMenu(fileName = "PlayerUpgrade", menuName = "Progression/Player Upgrade")]
public class PlayerUpgrade : UpgradeID
{
    [SerializeField] private PlayerUpgradeStat stat;

    public override bool IsPersistent => stat != PlayerUpgradeStat.Healing;

    public override bool CanApply(UpgradeContext context)
    {
        if (!base.CanApply(context) || context.PlayerStats == null || context.PlayerHealth == null)
            return false;

        return stat != PlayerUpgradeStat.Healing ||
               context.PlayerHealth.CurrentHealth < context.PlayerHealth.MaxHealth;
    }

    public override void Apply(UpgradeContext context)
    {
        switch (stat)
        {
            case PlayerUpgradeStat.MaxHealth:
                context.PlayerStats.IncreaseMaxHealth(Value);
                break;
            case PlayerUpgradeStat.MoveSpeed:
                context.PlayerStats.IncreaseMoveSpeed(Value);
                break;
            case PlayerUpgradeStat.Healing:
                context.PlayerStats.Heal(Value);
                break;
        }
    }
}
