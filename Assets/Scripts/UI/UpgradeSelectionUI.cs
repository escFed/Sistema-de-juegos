using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class UpgradeSelectionUI : MonoBehaviour
{
    [Header("Experience HUD")]
    [SerializeField] private Image experienceFill;
    [SerializeField] private TextMeshProUGUI experienceText;

    [Header("Upgrade Selection")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private Button[] choiceButtons;
    [SerializeField] private TextMeshProUGUI[] choiceLabels;

    private UpgradeController controller;
    private PlayerProgress progress;
    private Coroutine bindingRoutine;
    private bool cursorOverrideActive;
    private bool cursorWasVisible;
    private CursorLockMode cursorLockModeBeforeSelection;

    private void Awake()
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int choiceIndex = i;
            choiceButtons[i].onClick.AddListener(() => SelectChoice(choiceIndex));
        }

        choicePanel.SetActive(false);
    }

    private void OnEnable()
    {
        bindingRoutine = StartCoroutine(BindWhenPlayerIsReady());
    }

    private void OnDisable()
    {
        if (bindingRoutine != null)
        {
            StopCoroutine(bindingRoutine);
            bindingRoutine = null;
        }

        Unbind();
    }

    private IEnumerator BindWhenPlayerIsReady()
    {
        yield return new WaitUntil(() => WeaponManager.Instance != null && WeaponManager.Instance.TryGetComponent(out UpgradeController _));

        WeaponManager.Instance.TryGetComponent(out UpgradeController foundController);
        Bind(foundController);
        bindingRoutine = null;
    }

    private void Bind(UpgradeController foundController)
    {
        Unbind();

        controller = foundController;
        progress = controller.GetComponent<PlayerProgress>();

        controller.OnChoicesShown += ShowChoices;
        controller.OnChoicesHidden += HideChoices;
        progress.OnExperienceChanged += UpdateExperience;
        progress.OnLevelChanged += UpdateLevel;

        UpdateExperience(progress.CurrentExperience, progress.ExperienceRequired);

        if (controller.IsSelecting)
            ShowChoices(controller.CurrentChoices);
    }

    private void Unbind()
    {
        if (controller != null)
        {
            controller.OnChoicesShown -= ShowChoices;
            controller.OnChoicesHidden -= HideChoices;
        }

        if (progress != null)
        {
            progress.OnExperienceChanged -= UpdateExperience;
            progress.OnLevelChanged -= UpdateLevel;
        }

        controller = null;
        progress = null;
        if (choicePanel != null)
            choicePanel.SetActive(false);

        RestoreCursorState();
    }

    private void ShowChoices(IReadOnlyList<UpgradeID> choices)
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool hasChoice = i < choices.Count;
            choiceButtons[i].gameObject.SetActive(hasChoice);

            if (hasChoice)
            {
                UpgradeID option = choices[i];
                choiceLabels[i].text = $"<b>{option.DisplayName}</b>\n\n{option.Description}";
            }
        }

        ShowSystemCursor();
        choicePanel.SetActive(true);

        if (choiceButtons.Length > 0 && choiceButtons[0].gameObject.activeSelf)
            choiceButtons[0].Select();
    }

    private void HideChoices()
    {
        choicePanel.SetActive(false);
        RestoreCursorState();
    }

    private void ShowSystemCursor()
    {
        if (cursorOverrideActive)
            return;

        cursorWasVisible = Cursor.visible;
        cursorLockModeBeforeSelection = Cursor.lockState;
        cursorOverrideActive = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void RestoreCursorState()
    {
        if (!cursorOverrideActive)
            return;

        Cursor.lockState = cursorLockModeBeforeSelection;
        Cursor.visible = cursorWasVisible;
        cursorOverrideActive = false;
    }

    private void SelectChoice(int index)
    {
        controller?.SelectUpgrade(index);
    }

    private void UpdateLevel(int newLevel)
    {
        UpdateExperience(progress.CurrentExperience, progress.ExperienceRequired);
    }

    private void UpdateExperience(int current, int required)
    {
        float normalized = required > 0 ? Mathf.Clamp01((float)current / required) : 0f;
        experienceFill.fillAmount = normalized;
        experienceText.text = $"Nivel {progress.Level}    XP {current}/{required}";
    }
}
