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
        GameManager.Instance.ChangeState(GameManager.GameState.Lose);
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
        return new PlayerMemento
        {
            position = transform.position,
            health = Health.CurrentHealth,
            equippedWeaponName = data.equippedWeaponName,
            level = data.level,
            experience = data.experience
        };
    }

    public void RestoreMemento(PlayerMemento m)
    {
        transform.position = m.position;
        Health.SetCurrentHealth(m.health);

        data.equippedWeaponName = m.equippedWeaponName;
        data.level = m.level;
        data.experience = m.experience;
    }
}


