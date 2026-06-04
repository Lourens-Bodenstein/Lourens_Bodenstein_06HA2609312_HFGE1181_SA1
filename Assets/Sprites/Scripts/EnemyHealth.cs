using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private bool canDie = true;
    [SerializeField] private bool destroyOnDeath = true;
    [SerializeField] private float destroyDelay = 2.0f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string deathTriggerName = "Die";

    [HideInInspector] public UnityEvent onDeath;
    [HideInInspector] public UnityEvent<int, int> onHealthChanged;

    private int currentHealth;
    private bool isDead = false;

    // OPTIMIZATION: Cache the WaveManager reference to avoid expensive Find calls on mobile
    private WaveManager waveManager;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth, maxHealth);

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Cache reference on spawn
        waveManager = Object.FindFirstObjectByType<WaveManager>();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || currentHealth <= 0 || isDead)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        onHealthChanged?.Invoke(currentHealth, maxHealth);

        // Safe check for your Audio Singleton
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play("EnemyTakeDamage");
        }

        if (currentHealth <= 0 && canDie)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play("EnemyDeath");
        }

        onDeath?.Invoke();

        // Notify WaveManager instantly so the wave logic remains snappy on mobile
        if (waveManager != null)
        {
            waveManager.EnemyDefeated();
        }

        // Disable 2D colliders instantly so dead aliens don't block the player or incoming bullets
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        if (animator != null && !string.IsNullOrEmpty(deathTriggerName))
        {
            animator.SetTrigger(deathTriggerName);
        }

        if (destroyOnDeath)
        {
            Destroy(gameObject, destroyDelay);
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        onHealthChanged?.Invoke(currentHealth, maxHealth);

        // Re-enable collider if resetting/reusing enemies
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
        }
    }
}
