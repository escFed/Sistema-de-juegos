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
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;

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
        SetCurrentHealth(CurrentHealth - amount);
    }

    protected virtual void Die()
    {
        OnDeath?.Invoke(this);
        Destroy(gameObject);
    }
}


