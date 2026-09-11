using UnityEngine;

public class Bullet : MonoBehaviour, IPoolable
{
    private BulletPool pool;

    private float speed;
    private float damage;
    private float lifetime;

    private float timer;
    private Vector2 direction;

    private SpriteRenderer sr;

    private BulletType type;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Init(BulletPool owner)
    {
        pool = owner;
    }

    public void ApplyType(BulletType bulletType, float damageMultiplier = 1f)
    {
        if (bulletType == null)
        {
            Debug.LogError("[Bullet] BulletType == NULL en ApplyType, revis� el arma!");
            return;
        }

        type = bulletType;

        speed = type.speed;
        damage = type.damage * Mathf.Max(0f, damageMultiplier);
        lifetime = type.lifetime;

        if (sr != null)
        {
            sr.sprite = type.sprite;
        }
    }

    public void OnSpawn()
    {
        timer = 0f;
        gameObject.SetActive(true);
    }

    public void OnDespawn()
    {
        gameObject.SetActive(false);
    }

    public void Shoot(Vector2 dir)
    {
        direction = dir.normalized;
    }

    private void Update()
    {
        transform.position += (Vector3)direction * speed * Time.deltaTime;

        timer += Time.deltaTime;
        if (timer >= lifetime)
            pool.ReturnToPool(this);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<Bullet>() != null)
            return;

        HealthManager health = collision.GetComponent<HealthManager>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        if (type.hitEffectPrefab != null)
        {
            Instantiate(type.hitEffectPrefab, transform.position, Quaternion.identity);
        }

        pool.ReturnToPool(this);
    }
}
