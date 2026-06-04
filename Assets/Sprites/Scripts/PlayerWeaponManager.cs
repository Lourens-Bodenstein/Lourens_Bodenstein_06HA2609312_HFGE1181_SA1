using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerWeaponManager : MonoBehaviour
{
    [Header("Weapon Transforms")]
    public Transform weaponParent;
    [HideInInspector] public Transform weaponFirePoint;

    [Header("Current Weapon Info")]
    public GameObject currentWeaponGameObject;
    public GameObject currentPickup;

    [Header("Drop Settings")]
    public float dropForce = 5f;
    public float randomSpinForce = 300f;
    public float dropMoveDuration = 1f;
    public float pickupDelay = 10f;

    private WeaponBase currentWeaponScript;
    private PlayerHealth playerHealth;
    private Animator playerAnimator;
    private SpriteRenderer playerBodySpriteRenderer;

    private bool isHoldingFireButton = false;

    // ========================================================
    // PLACE 1: New tracker variable added with private fields
    // ========================================================
    private Sprite weaponSpriteToForce;

    private void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerAnimator = GetComponent<Animator>();
        playerBodySpriteRenderer = GetComponent<SpriteRenderer>();

        if (currentWeaponGameObject != null)
        {
            if (currentWeaponGameObject.transform.parent != weaponParent)
            {
                currentWeaponGameObject = Instantiate(currentWeaponGameObject, weaponParent.position, weaponParent.rotation, weaponParent);
            }
            else
            {
                currentWeaponGameObject.transform.localPosition = Vector3.zero;
                currentWeaponGameObject.transform.localRotation = Quaternion.identity;
            }

            currentWeaponScript = currentWeaponGameObject.GetComponentInChildren<WeaponBase>();

            // Hides the separate weapon prefab graphics to avoid the "gun holding gun" look
            SpriteRenderer gunRenderer = currentWeaponGameObject.GetComponentInChildren<SpriteRenderer>();
            if (gunRenderer != null) gunRenderer.enabled = false;

            WeaponData weaponData = currentWeaponGameObject.GetComponentInChildren<WeaponData>();
            if (weaponData != null)
            {
                currentPickup = weaponData.pickupPrefab;

                // ========================================================
                // PLACE 2A: Set initial forced sprite tracking inside Start
                // ========================================================
                if (weaponData.weaponSpriteVariant != null)
                {
                    weaponSpriteToForce = weaponData.weaponSpriteVariant;
                }

                // ==========================================
                // LINK TO UIManager: Set initial weapon HUD icon
                // ==========================================
                if (UIManager.Instance != null && weaponData.weaponHUDIcon != null)
                {
                    UIManager.Instance.UpdateWeaponIcon(weaponData.weaponHUDIcon);
                }
                // ==========================================
            }
        }
    }

    private void Update()
    {
        if (currentWeaponScript == null)
        {
            if (currentWeaponGameObject != null)
            {
                currentWeaponScript = currentWeaponGameObject.GetComponentInChildren<WeaponBase>();
            }
            return;
        }

        // SAFETY CHECK: Block old input if the game is paused OR if clicking on UI elements
        if (Time.timeScale == 0f) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        // Old Input System fallback triggers
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log($"SUCCESS: Hardware press forced a shot on active weapon: {currentWeaponScript.gameObject.name}");
            currentWeaponScript.TryShoot();
        }

        if (isHoldingFireButton && !playerHealth.isPlayerDead)
        {
            currentWeaponScript.TryShoot();
        }
    }

    // ========================================================
    // PLACE 3: New LateUpdate function positioned right under Update
    // ========================================================
    private void LateUpdate()
    {
        // LateUpdate runs AFTER the Animator updates its layout framework,
        // which lets us successfully overwrite its locked frame settings!
        if (weaponSpriteToForce != null && playerBodySpriteRenderer != null && !playerHealth.isPlayerDead)
        {
            playerBodySpriteRenderer.sprite = weaponSpriteToForce;
        }
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        // SAFETY CHECK: Block New Input System callbacks if the game is paused or clicking UI
        if (Time.timeScale == 0f)
        {
            isHoldingFireButton = false;
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            isHoldingFireButton = false;
            return;
        }

        Debug.Log($"INPUT DETECTED: OnShoot was called via Input System Action Map! Current State: {context.phase}");

        if (playerHealth.isPlayerDead)
        {
            isHoldingFireButton = false;
            return;
        }

        if (context.ReadValueAsButton())
        {
            isHoldingFireButton = true;
        }
        else
        {
            isHoldingFireButton = false;
        }
    }

    public void SwapWeapon(GameObject newWeaponPrefab, GameObject newPickupPrefab)
    {
        if (currentWeaponGameObject != null)
        {
            WeaponData weaponData = currentWeaponGameObject.GetComponent<WeaponData>();
            if (weaponData != null && weaponData.pickupPrefab != null)
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                Vector3 dropPos = transform.position + (Vector3)randomDir * 2f;

                GameObject droppedWeapon = Instantiate(weaponData.pickupPrefab, dropPos, Quaternion.Euler(0, 0, Random.Range(0f, 360f)));

                Collider2D dropCollider = droppedWeapon.GetComponent<Collider2D>();
                if (dropCollider != null)
                    StartCoroutine(EnablePickupAfterDelay(dropCollider, pickupDelay));

                Rigidbody2D rb = droppedWeapon.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.AddForce(randomDir * dropForce, ForceMode2D.Impulse);
                    rb.AddTorque(Random.Range(-randomSpinForce, randomSpinForce), ForceMode2D.Impulse);
                    StartCoroutine(StopDropMovement(rb));
                }
            }

            Destroy(currentWeaponGameObject);
        }

        currentWeaponGameObject = Instantiate(newWeaponPrefab, weaponParent.position, weaponParent.rotation, weaponParent);
        EquipWeapon(currentWeaponGameObject);
    }

    private void EquipWeapon(GameObject weaponPrefab)
    {
        currentWeaponScript = weaponPrefab.GetComponentInChildren<WeaponBase>();

        // Hides the separate weapon prefab graphics to avoid the double gun glitch on weapon swaps
        SpriteRenderer gunRenderer = weaponPrefab.GetComponentInChildren<SpriteRenderer>();
        if (gunRenderer != null) gunRenderer.enabled = false;

        WeaponData weaponData = weaponPrefab.GetComponentInChildren<WeaponData>();
        if (weaponData != null)
        {
            currentPickup = weaponData.pickupPrefab;

            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger(weaponData.idleTrigger);
            }

            // ========================================================
            // PLACE 2B: Update the forced tracking profile during a gun swap
            // ========================================================
            if (weaponData.weaponSpriteVariant != null)
            {
                weaponSpriteToForce = weaponData.weaponSpriteVariant;
            }

            // ==========================================
            // LINK TO UIManager: Update HUD icon on weapon swap
            // ==========================================
            if (UIManager.Instance != null && weaponData.weaponHUDIcon != null)
            {
                UIManager.Instance.UpdateWeaponIcon(weaponData.weaponHUDIcon);
            }
            // ==========================================
        }

        Transform firePointTransform = weaponPrefab.transform.Find("WeaponFirePoint");
        if (firePointTransform != null)
        {
            weaponFirePoint = firePointTransform;
            currentWeaponScript.firePoint = weaponFirePoint;
        }
    }

    private IEnumerator StopDropMovement(Rigidbody2D rb)
    {
        yield return new WaitForSeconds(dropMoveDuration);
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private IEnumerator EnablePickupAfterDelay(Collider2D collider, float delay)
    {
        if (collider != null) collider.enabled = false;
        yield return new WaitForSeconds(delay);
        if (collider != null) collider.enabled = true;
    }
}
