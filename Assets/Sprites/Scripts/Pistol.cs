using UnityEngine;

public class Pistol : WeaponBase
{
    [Header("Pistol Customization")]
    [SerializeField] private float bulletSpeed = 15f;
    [SerializeField] private int damageAmount = 20;

    protected override void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // MOBILE OPTIMIZATION: Drive bullet using low-overhead physics velocity
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.up * bulletSpeed;
        }

        // Initialize the custom damage amount
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.Initialize(damageAmount);
        }
    }
}