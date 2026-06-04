using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackDistanceLimit = 0.5f;
    [SerializeField] private float knockbackSpeed = 15f;

    private Animator playerAnimator;
    private Rigidbody2D rb;
    private Camera mainCamera;
    private PlayerHealth playerHealth;
    private PlayerWeaponManager playerWeaponManager;

    private Vector2 moveInput;
    private Vector2 mousePosition;
    private bool isKnockedBack = false;
    private Vector2 knockbackDirection;
    private Vector2 knockbackStartPos;
    private bool isSprinting = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        playerHealth = GetComponent<PlayerHealth>();
        playerWeaponManager = GetComponent<PlayerWeaponManager>();

        // Safely grabs animator from parent or child
        playerAnimator = GetComponentInChildren<Animator>() ?? GetComponentInParent<Animator>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        mousePosition = context.ReadValue<Vector2>();
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (playerAnimator == null) return;

        if (context.performed)
        {
            isSprinting = true;
            playerAnimator.SetBool("IsSprinting", true);

            if (playerWeaponManager != null && playerWeaponManager.currentWeaponGameObject != null)
            {
                WeaponData weaponData = playerWeaponManager.currentWeaponGameObject.GetComponent<WeaponData>();
                if (weaponData != null)
                {
                    playerAnimator.SetTrigger(weaponData.sprintTrigger);
                }
            }
        }
        else if (context.canceled)
        {
            isSprinting = false;
            playerAnimator.SetBool("IsSprinting", false);
        }
    }

    private void FixedUpdate()
    {
        // Prevent all actions if dead
        if (playerHealth != null && playerHealth.isPlayerDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        RotateTowardsMouse();

        // Handle Movement OR Knockback completely isolated
        if (isKnockedBack)
        {
            ExecuteKnockback();
        }
        else
        {
            MoveRelativeToScreen();
        }
    }

    private void RotateTowardsMouse()
    {
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mousePosition);
        Vector2 direction = mouseWorldPos - rb.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }

    private void MoveRelativeToScreen()
    {
        float speed = isSprinting ? moveSpeed * sprintMultiplier : moveSpeed;
        rb.linearVelocity = moveInput.normalized * speed;
    }

    private void ExecuteKnockback()
    {
        float distTravelled = Vector2.Distance(rb.position, knockbackStartPos);
        if (distTravelled >= knockbackDistanceLimit)
        {
            isKnockedBack = false;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = knockbackDirection * knockbackSpeed;
        }
    }

    public void ApplyKnockback(Vector2 combinedForce)
    {
        isKnockedBack = true;
        knockbackStartPos = rb.position;
        // Uses the vector magnitude as the dynamic speed
        knockbackDirection = combinedForce.normalized;
        knockbackSpeed = combinedForce.magnitude;
    }

}
