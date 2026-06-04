using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int damageAmount = 10;
    [SerializeField] private float damageCooldown = 1f;

    private float nextDamageTime = 0f;

    // Triggered when an enemy collides with the player's collider
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Check if the object we ran into is the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Rate-limit damage so the player doesn't instantly melt in 1 frame
            if (Time.time >= nextDamageTime)
            {
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

                if (playerHealth != null)
                {
                    // Pass damage amount and the enemy's current position for knockback calculations
                    playerHealth.TakeDamage(damageAmount, transform.position);

                    // Set cooldown timestamp
                    nextDamageTime = Time.time + damageCooldown;
                }
            }
        }
    }
}
