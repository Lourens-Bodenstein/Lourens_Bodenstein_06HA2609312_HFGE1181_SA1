using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AlienProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damageValue = 10;
    [SerializeField] private float lifetime = 5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Move forward relative to how the projectile is rotated
        rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if we hit the player
        PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            // Use projectile position as the hit source for knockback calculation
            playerHealth.TakeDamage(damageValue, transform.position);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Obstacle") || collision.CompareTag("Wall"))
        {
            // Destroy bullet if it hits environmental objects
            Destroy(gameObject);
        }
    }
}
