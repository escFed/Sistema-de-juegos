using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerProgress), typeof(PlayerStats), typeof(WeaponManager))]
public class UpgradeController : MonoBehaviour
{
    [SerializeField] private UpgradeCatalog catalog;
    [SerializeField] private int choicesPerLevel = 3;

    private List<UpgradeID> currentChoices = new List<UpgradeID>();
    private Dictionary<string, int> appliedUpgradeStacks = new Dictionary<string, int>();

    private PlayerProgress progress;
    private UpgradeContext context;
    private float timeScaleBeforeSelection = 1f;

    public bool IsSelecting { get; private set; }
    public IReadOnlyList<UpgradeID> CurrentChoices => currentChoices;

    public event Action<IReadOnlyList<UpgradeID>> OnChoicesShown;
    public event Action OnChoicesHidden;

    private void Awake()
    {
        progress = GetComponent<PlayerProgress>();
        context = new UpgradeContext(GetComponent<PlayerStats>(), GetComponent<PlayerHealth>(), GetComponent<WeaponManager>());
    }

    private void OnEnable()
    {
        progress.OnUpgradeChoiceRequested += ShowChoices;
    }

    private void OnDisable()
    {
        progress.OnUpgradeChoiceRequested -= ShowChoices;
        CloseSelection();
    }

    public void SelectUpgrade(int index)
    {
        if (!IsSelecting || index < 0 || index >= currentChoices.Count)
            return;

        UpgradeID upgrade = currentChoices[index];
        upgrade.Apply(context);

        if (upgrade.IsPersistent)
            RecordAppliedUpgrade(upgrade.Id);

        CloseSelection();
        progress.CompleteUpgradeChoice();
    }

    public List<UpgradeStack> CaptureUpgradeStacks()
    {
        var captured = new List<UpgradeStack>(appliedUpgradeStacks.Count);

        foreach (KeyValuePair<string, int> pair in appliedUpgradeStacks)
            captured.Add(new UpgradeStack(pair.Key, pair.Value));

        return captured;
    }

    public void RestoreUpgradeStacks(IReadOnlyList<UpgradeStack> stacks)
    {
        if (stacks == null || catalog == null)
            return;

        if (appliedUpgradeStacks.Count > 0)
        {
            Debug.LogWarning("[Upgrades] Solo se pueden restaurar mejoras sobre una run nueva.", this);
            return;
        }

        for (int i = 0; i < stacks.Count; i++)
        {
            UpgradeStack stack = stacks[i];
            UpgradeID upgrade = catalog.FindById(stack.upgradeId);

            if (upgrade == null || !upgrade.IsPersistent)
                continue;

            int count = Mathf.Max(0, stack.count);
            for (int application = 0; application < count; application++)
                upgrade.Apply(context);

            if (count > 0)
                appliedUpgradeStacks[upgrade.Id] = count;
        }
    }

    private void ShowChoices()
    {
        if (IsSelecting)
            return;

        if (catalog == null)
        {
            Debug.LogError("[Upgrades] No hay un UpgradeCatalog asignado.", this);
            progress.CompleteUpgradeChoice();
            return;
        }

        IList<UpgradeID> generatedChoices = catalog.GetRandomChoices(choicesPerLevel, context);

        currentChoices.Clear();
        currentChoices.AddRange(generatedChoices);

        if (currentChoices.Count == 0)
        {
            progress.CompleteUpgradeChoice();
            return;
        }

        timeScaleBeforeSelection = Time.timeScale;
        Time.timeScale = 0f;
        IsSelecting = true;
        OnChoicesShown?.Invoke(currentChoices);
    }

    private void CloseSelection()
    {
        if (!IsSelecting)
            return;

        IsSelecting = false;
        Time.timeScale = timeScaleBeforeSelection;
        OnChoicesHidden?.Invoke();
        currentChoices.Clear();
    }

    private void RecordAppliedUpgrade(string upgradeId)
    {
        if (string.IsNullOrWhiteSpace(upgradeId))
            return;

        appliedUpgradeStacks.TryGetValue(upgradeId, out int count);
        appliedUpgradeStacks[upgradeId] = count + 1;
    }
}
