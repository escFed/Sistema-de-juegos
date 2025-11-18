using UnityEngine;

public class EnemyHealth : HealthManager
{
    public EnemyType typeData;

    private void Start()
    {
        Initialize(typeData.maxHealth);
    }

    protected override void Die()
    {
        base.Die();
    }
}


