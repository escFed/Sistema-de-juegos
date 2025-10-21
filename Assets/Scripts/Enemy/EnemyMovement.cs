using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Transform player;
    private float moveSpeed;

    public void Init(float speed)
    {
        moveSpeed = speed;
        player = GameObject.FindWithTag("Player")?.transform;
    }

    private void Update()
    {
        if (player == null) return;

        Vector2 dir = (player.position - transform.position).normalized;
        transform.position += (Vector3)dir * moveSpeed * Time.deltaTime;
    }
}

