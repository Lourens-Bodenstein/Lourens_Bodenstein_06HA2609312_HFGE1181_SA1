using UnityEngine;
using System.Collections;

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Weapon Stats")]
    [SerializeField] protected float fireRate = 0.5f;
    [SerializeField] protected int maxAmmo = 6;
    [SerializeField] protected float reloadTime = 1.5f;
    [SerializeField] protected GameObject bulletPrefab;

    [SerializeField] public Transform firePoint;

    [Header("Animator")]
    private Animator playerAnimator;

    protected int currentAmmo;
    protected float nextFireTime = 0f;
    protected bool isReloading = false;

    public System.Action<int, int> OnAmmoChanged;

    protected virtual void Start()
    {
        if (firePoint == null)
        {
            Transform foundFirePoint = transform.Find("WeaponFirePoint");
            if (foundFirePoint != null)
            {
                firePoint = foundFirePoint;
            }
            else
            {
                Debug.LogError($"Missing a child GameObject named 'WeaponFirePoint' on {gameObject.name}!");
            }
        }

        currentAmmo = maxAmmo;
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);

        playerAnimator = GetComponentInParent<Animator>();

        // Ensure the bar resets to 0 progress at spawn
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateReloadProgress(0f);
        }
    }

    public void TryShoot()
    {
        if (Time.time < nextFireTime || isReloading || currentAmmo <= 0)
            return;

        Shoot();

        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("ShootWeapon");

        WeaponData weaponData = this.GetComponent<WeaponData>();

        if (playerAnimator != null && weaponData != null && !string.IsNullOrEmpty(weaponData.shootTrigger))
        {
            playerAnimator.SetTrigger(weaponData.shootTrigger);
        }

        currentAmmo--;
        nextFireTime = Time.time + fireRate;

        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);

        if (currentAmmo <= 0)
        {
            Reload();
        }
    }

    protected virtual IEnumerator ReloadCoroutine()
    {
        isReloading = true;

        // FEEDBACK: Turn on your "RELOADING..." text container layout
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetReloadActive(true);
        }

        // Wait for the duration of the reload time
        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;

        // FEEDBACK: Hide the "RELOADING..." text container layout when done
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetReloadActive(false);
        }

        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }

    public void Reload()
    {
        if (!isReloading)
            StartCoroutine(ReloadCoroutine());
    }

    // Safety fallback: If you drop/swap weapons while reloading, turn off the HUD container
    protected virtual void OnDisable()
    {
        if (isReloading && UIManager.Instance != null)
        {
            UIManager.Instance.SetReloadActive(false);
            isReloading = false;
        }
    }

    protected abstract void Shoot();
}
