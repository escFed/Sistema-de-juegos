using UnityEngine;

[RequireComponent(typeof(EnemyMovement), typeof(EnemyHealth))]
public class Enemy : MonoBehaviour
{
    public EnemyType typeData;

    private EnemyMovement movement;
    private EnemyHealth health;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        health = GetComponent<EnemyHealth>();

        health.OnDeath += HandleDeath;
    }

    private void Start()
    {
        movement.Init(typeData.moveSpeed);
    }

    private void HandleDeath(HealthManager h)
    {
        Debug.Log("[Enemy] destruido");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth player = collision.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(typeData.damage);
            }

            health.TakeDamage(health.MaxHealth);
        }
    }
}



