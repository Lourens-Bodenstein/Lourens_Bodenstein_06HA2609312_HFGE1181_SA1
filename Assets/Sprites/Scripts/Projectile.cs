using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 15f; // Note: Your EnemyAI script can override this value via Rigidbody velocity
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifetime = 5f;

    void Start()
    {
        // Safe clean up to prevent memory leaks on mobile devices
        Destroy(gameObject, lifetime);
    }

    // MOBILE OPTIMIZATION: Removed the Update loop entirely. 
    // Moving via physics (Rigidbody2D.linearVelocity) uses significantly less mobile battery.

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the projectile collided with the player
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.gameObject.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                // Added transform.position to satisfy the hitSource argument!
                playerHealth.TakeDamage(damage, transform.position);
            }

            // Destroy the bullet immediately on hitting the player
            Destroy(gameObject);
            return;
        }

        // Destroy the bullet if it hits solid graveyard walls or barriers
        if (other.gameObject.CompareTag("StopBox") || other.gameObject.layer == LayerMask.NameToLayer("Walls"))
        {
            Destroy(gameObject);
        }
    }
}