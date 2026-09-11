using System;
using UnityEngine;

public abstract class HealthManager : MonoBehaviour
{
    public float MaxHealth { get; protected set; }
    public float CurrentHealth { get; protected set; }

    public event Action<float> OnHealthChanged;
    public event Action<HealthManager> OnDeath;

    protected void Initialize(float maxHealth)
    {
        MaxHealth = Mathf.Max(1f, maxHealth);
        CurrentHealth = MaxHealth;

        OnHealthChanged?.Invoke(CurrentHealth / MaxHealth);
    }

    public void SetCurrentHealth(float value)
    {
        CurrentHealth = Mathf.Clamp(value, 0, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth / MaxHealth);

        if (CurrentHealth <= 0)
            Die();
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f)
            return;

        SetCurrentHealth(CurrentHealth - amount);
    }

    public void Heal(float amount)
    {
        if (amount <= 0f || CurrentHealth <= 0f)
            return;

        SetCurrentHealth(CurrentHealth + amount);
    }

    public void IncreaseMaxHealth(float amount, bool healByAddedAmount)
    {
        if (amount <= 0f)
            return;

        MaxHealth += amount;

        if (healByAddedAmount)
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);

        OnHealthChanged?.Invoke(CurrentHealth / MaxHealth);
    }

    protected virtual void Die()
    {
        OnDeath?.Invoke(this);
        Destroy(gameObject);
    }
}


