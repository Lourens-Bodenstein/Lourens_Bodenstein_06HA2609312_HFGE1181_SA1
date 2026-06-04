using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float knockbackForce = 10f;

    private bool isPiercing = false;
    private float currentLifetimeCounter = 0f; // Track lifetime manually to respect pausing

    // Using Update exclusively for a pause-safe timer is highly optimized.
    private void Update()
    {
        currentLifetimeCounter += Time.deltaTime; // Time.deltaTime becomes 0 when paused!

        if (currentLifetimeCounter >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(int damageAmount)
    {
        damage = damageAmount;
    }

    public void SetPiercing(bool value)
    {
        isPiercing = value;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            EnemyAI enemyAI = other.GetComponent<EnemyAI>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play("EnemyHit");
                }
            }

            if (enemyAI != null)
            {
                Vector2 knockbackDir = ((Vector2)other.transform.position - (Vector2)transform.position).normalized;
                enemyAI.ApplyKnockback(knockbackDir, knockbackForce);
            }

            if (!isPiercing)
            {
                Destroy(gameObject);
            }
        }
        else if (other.CompareTag("StopBox") || other.gameObject.layer == LayerMask.NameToLayer("Walls"))
        {
            Destroy(gameObject);
        }
    }
}
