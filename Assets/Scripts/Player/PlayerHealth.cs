using UnityEngine;

public class PlayerHealth : HealthManager
{
    public PlayerData data;

    private void Start()
    {
        if (data == null)
        {
            Debug.LogError("[PlayerHealth] No hay PlayerData asignado.", this);
            Initialize(100f);
            return;
        }

        Initialize(data.maxHealth);
    }

    protected override void Die()
    {
        base.Die();

        GameManager.Instance.ChangeState(GameState.Lose);

    }
}



