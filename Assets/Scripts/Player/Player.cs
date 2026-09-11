using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerHealth))]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public PlayerData data;

    public PlayerController Controller { get; private set; }
    public PlayerHealth Health { get; private set; }

    private IPlayerState currentState;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Controller = GetComponent<PlayerController>();
        Health = GetComponent<PlayerHealth>();
    }

    private void Start()
    {
        Controller.SetMoveSpeed(data.moveSpeed);

        Health.OnDeath += HandlePlayerDeath;
        Health.OnHealthChanged += HandleHealthChanged;

        ChangeState(new IdleState());
    }

    private void Update()
    {
        currentState?.OnUpdate(this);
    }

    public void ChangeState(IPlayerState newState)
    {
        currentState?.OnExit(this);
        currentState = newState;
        currentState?.OnEnter(this);
    }

    private void HandlePlayerDeath(HealthManager h)
    {
        GameManager.Instance.ChangeState(GameState.Lose);
    }

    private void HandleHealthChanged(float percentage)
    {
        // Actualizar UI 
    }

    private void OnDestroy()
    {
        if (Health != null)
        {
            Health.OnDeath -= HandlePlayerDeath;
            Health.OnHealthChanged -= HandleHealthChanged;
        }
    }

    public PlayerMemento CreateMemento()
    {
        PlayerProgress progress = GetComponent<PlayerProgress>();
        UpgradeController upgrades = GetComponent<UpgradeController>();

        return new PlayerMemento
        {
            position = transform.position,
            health = Health.CurrentHealth,
            equippedWeaponName = data.equippedWeaponName,
            level = progress != null ? progress.Level : 1,
            experience = progress != null ? progress.CurrentExperience : 0,
            upgradeStacks = upgrades != null ? upgrades.CaptureUpgradeStacks() : new System.Collections.Generic.List<UpgradeStack>()
        };
    }

    public void RestoreMemento(PlayerMemento m)
    {
        transform.position = m.position;

        data.equippedWeaponName = m.equippedWeaponName;

        PlayerProgress progress = GetComponent<PlayerProgress>();
        if (progress != null)
            progress.RestoreProgress(m.level, m.experience);

        UpgradeController upgrades = GetComponent<UpgradeController>();
        if (upgrades != null)
            upgrades.RestoreUpgradeStacks(m.upgradeStacks);

        Health.SetCurrentHealth(m.health);
    }
}


