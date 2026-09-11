using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerController), typeof(PlayerHealth))]
public class PlayerStats : MonoBehaviour
{
    private PlayerController playerController;
    private PlayerHealth playerHealth;
    private float baseMoveSpeed;
    private float moveSpeedBonus;

    public float MoveSpeed => baseMoveSpeed * (1f + moveSpeedBonus);

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();
        baseMoveSpeed = playerHealth.data != null ? playerHealth.data.moveSpeed : 5f;
        ApplyMoveSpeed();
    }

    public void IncreaseMaxHealth(float amount)
    {
        if (amount <= 0f)
            return;

        playerHealth.IncreaseMaxHealth(amount, true);
    }

    public void IncreaseMoveSpeed(float percent)
    {
        if (percent <= 0f)
            return;

        moveSpeedBonus += percent;
        ApplyMoveSpeed();
    }

    public void Heal(float amount)
    {
        playerHealth.Heal(amount);
    }

    private void ApplyMoveSpeed()
    {
        playerController.SetMoveSpeed(MoveSpeed);
    }
}
