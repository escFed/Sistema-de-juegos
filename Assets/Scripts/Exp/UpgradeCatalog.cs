using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeCatalog", menuName = "Progression/Upgrade Catalog")]
public class UpgradeCatalog : ScriptableObject
{
    [SerializeField] private List<UpgradeID> upgrades = new List<UpgradeID>();

    public IList<UpgradeID> GetRandomChoices(int count, UpgradeContext context)
    {
        var available = new List<UpgradeID>(upgrades.Count);

        for (int i = 0; i < upgrades.Count; i++)
        {
            UpgradeID upgrade = upgrades[i];
            if (upgrade != null && upgrade.CanApply(context))
                available.Add(upgrade);
        }

        int choiceCount = Mathf.Min(Mathf.Max(0, count), available.Count);
        var choices = new List<UpgradeID>(choiceCount);

        for (int i = 0; i < choiceCount; i++)
        {
            int randomIndex = Random.Range(0, available.Count);
            choices.Add(available[randomIndex]);
            available.RemoveAt(randomIndex);
        }

        return choices;
    }

    public UpgradeID FindById(string upgradeId)
    {
        if (string.IsNullOrWhiteSpace(upgradeId))
            return null;

        for (int i = 0; i < upgrades.Count; i++)
        {
            UpgradeID upgrade = upgrades[i];
            if (upgrade != null && upgrade.Id == upgradeId)
                return upgrade;
        }

        return null;
    }
}
