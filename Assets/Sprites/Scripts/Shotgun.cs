using UnityEngine;

public class Shotgun : WeaponBase
{
    [Header("Shotgun Customization")]
    [SerializeField] private int pelletCount = 6;
    [SerializeField] private float spreadAngle = 15f;
    [SerializeField] private float pelletSpeed = 12f;
    [SerializeField] private int damagePerPellet = 10;

    protected override void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        for (int i = 0; i < pelletCount; i++)
        {
            // Calculate a random spread angle for each pellet
            float angle = Random.Range(-spreadAngle, spreadAngle);
            Quaternion pelletRotation = firePoint.rotation * Quaternion.Euler(0, 0, angle);

            GameObject pellet = Instantiate(bulletPrefab, firePoint.position, pelletRotation);

            // MOBILE OPTIMIZATION: Push every individual pellet forward via physics vectors
            Rigidbody2D rb = pellet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // pellet.transform.up uses the newly calculated random rotation direction
                rb.linearVelocity = pellet.transform.up * pelletSpeed;
            }

            Bullet bulletScript = pellet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.Initialize(damagePerPellet);
            }
        }
    }
}