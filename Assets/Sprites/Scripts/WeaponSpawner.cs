using UnityEngine;

public class WeaponSpawner : MonoBehaviour
{
    [Header("Weapon Settings")]
    public GameObject[] weaponPrefabs; 
    public Transform[] spawnPositions; 

    private GameObject[] spawnedWeapons;

    void Start()
    {
        spawnedWeapons = new GameObject[weaponPrefabs.Length];
        SpawnAllWeapons();
    }

    // Call this public method whenever a new wave starts
    public void RespawnWeaponsForNewWave()
    {
        ClearExistingWeapons();
        SpawnAllWeapons();
    }

    void SpawnAllWeapons()
    {
        for (int i = 0; i < weaponPrefabs.Length; i++)
        {
            if (weaponPrefabs[i] != null && spawnPositions[i] != null)
            {
                // Spawn the weapon at the designated position
                spawnedWeapons[i] = Instantiate(weaponPrefabs[i], spawnPositions[i].position, Quaternion.identity);
            }
        }
    }

    void ClearExistingWeapons()
    {
        for (int i = 0; i < spawnedWeapons.Length; i++)
        {
            // If the weapon wasn't picked up and still exists on the ground, destroy it
            if (spawnedWeapons[i] != null)
            {
                Destroy(spawnedWeapons[i]);
            }
        }
    }
}
