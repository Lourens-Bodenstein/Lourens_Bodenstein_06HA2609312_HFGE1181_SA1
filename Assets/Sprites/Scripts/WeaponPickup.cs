using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Weapon Configuration")]
    [SerializeField] private GameObject weaponPrefabToEquip;
    [SerializeField] private GameObject pickupPrefabSelf; // Point to this exact pickup prefab asset

    private void OnTriggerEnter2D(Collider2D other)
    {
        // DIAGNOSTIC LOG: Prints the name of ANY object that touches the pickup crate box
        Debug.Log($"PICKUP BOX HIT BY: {other.gameObject.name} (Tag: {other.gameObject.tag})");

        if (other.CompareTag("Player"))
        {
            PlayerWeaponManager weaponManager = other.GetComponent<PlayerWeaponManager>();

            if (weaponManager != null && weaponPrefabToEquip != null && pickupPrefabSelf != null)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.Play("WeaponPickup");
                }

                weaponManager.SwapWeapon(weaponPrefabToEquip, pickupPrefabSelf);
                Destroy(gameObject);
            }
            else
            {
                // Error handling fallback check
                Debug.LogError($"PICKUP ERROR: One of your prefab reference slots on {gameObject.name} is empty inside the Inspector!");
            }
        }
    }
}
