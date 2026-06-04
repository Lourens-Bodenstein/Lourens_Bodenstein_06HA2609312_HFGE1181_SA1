using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float minimumPlayerDistance = 0.5f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private float stunDurationAfterKnockback = 0.5f;

    [Header("Projectile")]
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private float projectileSpeed = 5f; // Fixed speed to make it meaningful
    [SerializeField] private string attackTriggerName = "Attack";

    private Transform enemy;
    private Rigidbody2D rb;
    private Animator animator;
    private GameObject playerObj;

    private bool isKnockedBack = false;
    private bool isAttacking = false;
    private float fireRateTimer = 0f;
    private float knockbackTimer = 0f;
    private float stunTimer = 0f;
    private bool isStunned = false;

    private void Awake()
    {
        // Enforce optimized layer checks across alien objects
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer != -1)
        {
            Physics2D.IgnoreLayerCollision(enemyLayer, enemyLayer, true);
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            enemy = playerObj.transform;
        }

        // Automatically looks for a child object named "FirePoint" 
        if (firePoint == null)
        {
            firePoint = transform.Find("FirePoint");
        }
    }


    private void Update()
    {
        // 1. Process Timers safely inside Update loops
        if (isKnockedBack)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f)
            {
                isKnockedBack = false;
                rb.linearVelocity = Vector2.zero;
                isStunned = true;
                stunTimer = stunDurationAfterKnockback;
            }
            if (animator != null) animator.SetBool("isWalking", false);
            return;
        }

        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
            {
                isStunned = false;
            }
            else
            {
                if (animator != null) animator.SetBool("isWalking", false);
                return;
            }
        }

        if (isAttacking)
        {
            fireRateTimer -= Time.deltaTime;
            if (fireRateTimer <= 0f)
            {
                AttackPlayer();
            }
        }
    }

    private void FixedUpdate()
    {
        // MOBILE OPTIMIZATION: Physics updates must stay inside FixedUpdate
        if (enemy == null || playerObj == null)
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetBool("isWalking", false);
            return;
        }

        float currentDistance = Vector2.Distance(transform.position, enemy.position);

        // Manage Rotations
        if (currentDistance > minimumPlayerDistance)
        {
            RotateTowardsPlayer();
        }
        else
        {
            RotateAwayFromPlayer();
        }

        // Manage Velocities 
        HandleMovementAndCombat(currentDistance);
    }

    private void HandleMovementAndCombat(float distance)
    {
        // Prevent action execution if player script reveals death state
        PlayerHealth pH = playerObj.GetComponent<PlayerHealth>();
        if (pH != null && pH.isPlayerDead)
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetBool("isWalking", false);
            return;
        }

        // Replaced illegal "!<=" syntax safely
        if (distance > attackRange)
        {
            isAttacking = false;
        }

        // Mobile Performance conversion from transform.position to rb.linearVelocity
        if (distance > attackRange)
        {
            Vector2 targetDirection = ((Vector2)enemy.position - rb.position).normalized;
            rb.linearVelocity = targetDirection * moveSpeed;
            if (animator != null) animator.SetBool("isWalking", true);
        }
        else if (distance <= attackRange && distance > minimumPlayerDistance)
        {
            isAttacking = true;
            rb.linearVelocity = Vector2.zero; // Stand and fire
            if (animator != null) animator.SetBool("isWalking", false);
        }
        else if (distance <= minimumPlayerDistance)
        {
            Vector2 escapeDirection = (rb.position - (Vector2)enemy.position).normalized;
            rb.linearVelocity = escapeDirection * moveSpeed;
            if (animator != null) animator.SetBool("isWalking", true);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetBool("isWalking", false);
        }
    }

    private void RotateTowardsPlayer()
    {
        Vector2 direction = ((Vector2)enemy.position - rb.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90.0f;
        rb.rotation = angle;
    }

    private void RotateAwayFromPlayer()
    {
        Vector2 direction = (rb.position - (Vector2)enemy.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90.0f;
        rb.rotation = angle;
    }

    private void AttackPlayer()
    {
        if (animator != null) animator.SetTrigger(attackTriggerName);

        if (projectile != null && firePoint != null)
        {
            GameObject bullet = Instantiate(projectile, firePoint.position, firePoint.rotation);

            // Push the generated bullet forward safely via physics manipulation
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
            if (bulletRb != null)
            {
                bulletRb.linearVelocity = firePoint.up * projectileSpeed;
            }
        }
        fireRateTimer = fireRate;
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        isKnockedBack = true;
        knockbackTimer = knockbackDuration;
        rb.linearVelocity = direction.normalized * force;
        if (animator != null) animator.SetBool("isWalking", false);
    }
}
