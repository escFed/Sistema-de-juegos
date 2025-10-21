using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerHealth))]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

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
        ChangeState(new IdleState());
        Health.OnDeath += HandleDeath;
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

    private void HandleDeath(Health h)
    {
        Debug.Log("Jugador ha muerto");
        GameManager.Instance.ChangeState(GameManager.GameState.Lose);
    }

    private void OnDestroy()
    {
        if (Health != null)
            Health.OnDeath -= HandleDeath;
    }
}


