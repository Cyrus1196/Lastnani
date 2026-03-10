using UnityEngine;

public class ZombieProjectile : MonoBehaviour
{
    public int damage = 10;
    public float lifetime = 5f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void FixedUpdate()
    {
        // Rotate projectile to match its movement direction
        if (rb != null && rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;

            // If your sprite is backwards, change 0f to 180f
            transform.rotation = Quaternion.Euler(0f, 0f, angle + 180f);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Damage player
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();

            if (player != null)
            {
                player.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        // Destroy when hitting environment
        if (collision.CompareTag("Wall") || collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}