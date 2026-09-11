using System;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerProgress : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private ExperienceCount experienceCount;

    [Header("Experience")]
    [SerializeField] private int baseExperienceRequired = 100;
    [SerializeField] private int experienceGrowthPerLevel = 25;

    private int currentExperience;
    private int level = 1;
    private int pendingUpgradeChoices;

    public int CurrentExperience => currentExperience;
    public int Level => level;
    public int ExperienceRequired => CalculateExperienceRequired(level);
    public int PendingUpgradeChoices => pendingUpgradeChoices;

    public event Action<int, int> OnExperienceChanged;
    public event Action<int> OnLevelChanged;
    public event Action OnUpgradeChoiceRequested;

    private void OnEnable()
    {
        if (experienceCount != null)
            experienceCount.ExperienceGained += AddExperience;
    }

    private void OnDisable()
    {
        if (experienceCount != null)
            experienceCount.ExperienceGained -= AddExperience;
    }

    private void Start()
    {
        NotifyCurrentState();
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
            return;

        currentExperience += amount;
        bool leveledUp = false;

        while (currentExperience >= ExperienceRequired)
        {
            currentExperience -= ExperienceRequired;
            level++;
            pendingUpgradeChoices++;
            leveledUp = true;
            OnLevelChanged?.Invoke(level);
        }

        OnExperienceChanged?.Invoke(currentExperience, ExperienceRequired);

        if (leveledUp && pendingUpgradeChoices > 0)
            OnUpgradeChoiceRequested?.Invoke();
    }

    public void CompleteUpgradeChoice()
    {
        if (pendingUpgradeChoices <= 0)
            return;

        pendingUpgradeChoices--;

        if (pendingUpgradeChoices > 0)
            OnUpgradeChoiceRequested?.Invoke();
    }

    public void RestoreProgress(int restoredLevel, int restoredExperience)
    {
        level = Mathf.Max(1, restoredLevel);
        currentExperience = Mathf.Clamp(restoredExperience, 0, ExperienceRequired - 1);
        pendingUpgradeChoices = 0;
        NotifyCurrentState();
    }

    private int CalculateExperienceRequired(int targetLevel)
    {
        return Mathf.Max(1, baseExperienceRequired + (targetLevel - 1) * experienceGrowthPerLevel);
    }

    private void NotifyCurrentState()
    {
        OnLevelChanged?.Invoke(level);
        OnExperienceChanged?.Invoke(currentExperience, ExperienceRequired);
    }
}
