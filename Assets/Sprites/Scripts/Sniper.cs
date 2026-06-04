using UnityEngine;

public class Sniper : WeaponBase
{
    [Header("Sniper Customization")]
    [SerializeField] private float bulletSpeed = 25f; // High velocity
    [SerializeField] private int damageAmount = 100; // High damage

    protected override void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // MOBILE OPTIMIZATION: High-speed physics push
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.up * bulletSpeed;
        }

        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null)
        {
            b.Initialize(damageAmount);
            b.SetPiercing(true); // Tells Bullet.cs to ignore destruction on the first enemy impact!
        }
    }
}