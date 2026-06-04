using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private bool destroyOnDeath = false;
    [SerializeField] private float destroyDelay = 5.0f;

    [Header("Damage Response")]
    [SerializeField] private float invincibilityDuration = 1f;
    [SerializeField] private float knockbackForce = 5f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string deathTriggerName = "Die";

    [Header("Level Restart Settings")]
    [Tooltip("How long to wait after dying before the level restarts")]
    [SerializeField] private float restartDelay = 2.0f;

    [HideInInspector] public UnityEvent onDeath = new UnityEvent();
    [HideInInspector] public UnityEvent<int, int> onHealthChanged = new UnityEvent<int, int>();
    public bool isPlayerDead = false;

    private int currentHealth;
    private bool isInvincible = false;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        currentHealth = maxHealth;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void Start()
    {
        onHealthChanged?.Invoke(currentHealth, maxHealth);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(int amount, Vector2 hitSource)
    {
        if (amount <= 0 || currentHealth <= 0 || isInvincible)
            return;

        currentHealth -= amount;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play("PlayerHurt");
        }
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        onHealthChanged?.Invoke(currentHealth, maxHealth);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play("PlayerTakeDamage");
        }

        PlayerController playerController = GetComponent<PlayerController>();
        if (playerController != null)
        {
            Vector2 knockbackDir = ((Vector2)rb.position - hitSource).normalized;
            playerController.ApplyKnockback(knockbackDir * knockbackForce);
        }

        StartCoroutine(InvincibilityCoroutine());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        onHealthChanged?.Invoke(currentHealth, maxHealth);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }
    }

    private void Die()
    {
        if (isPlayerDead) return;
        isPlayerDead = true;

        onDeath?.Invoke();

        if (animator != null && !string.IsNullOrEmpty(deathTriggerName))
        {
            animator.SetTrigger(deathTriggerName);
        }

        gameObject.tag = "Untagged";

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play("PlayerDeath");
        }

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.linearVelocity = Vector2.zero;
        }

        PlayerController playerController = GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // ===================================================
        // FEEDBACK LOOP: Show the "You Died" Panel immediately on death
        // ===================================================
        if (UIManager.Instance != null)
        {
            UIManager.Instance.TriggerGameOver();
        }
        // ===================================================

        // TRIGGER THE RESTART TIMER
        StartCoroutine(RestartLevelCoroutine());

        if (destroyOnDeath)
        {
            Destroy(gameObject, destroyDelay);
        }
    }
    private IEnumerator RestartLevelCoroutine()
    {
        // Wait for the animation/death sound to wrap up
        yield return new WaitForSeconds(restartDelay);

        // Fetch the active scene index and reload it completely
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        float elapsed = 0f;
        while (elapsed < invincibilityDuration)
        {
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.3f);
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.2f;
        }

        spriteRenderer.color = originalColor;
        isInvincible = false;
    }
}
