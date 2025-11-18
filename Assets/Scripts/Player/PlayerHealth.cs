using UnityEngine;

public class PlayerHealth : HealthManager
{
    public PlayerData data;

    private void Start()
    {
        Initialize(data.maxHealth);
    }

    protected override void Die()
    {
        base.Die();

        GameManager.Instance.ChangeState(GameManager.GameState.Lose);

    }
}



