using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public int enemyCount = 5;
        public float spawnInterval = 0.5f;
        public GameObject enemyPrefabForThisWave;
    }

    [Header("Waves")]
    [SerializeField] private List<Wave> waves = new List<Wave>();

    [Header("Spawning")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject enemyPrefab;

    [Header("Timing")]
    [SerializeField] private float timeBetweenWaves = 10f;

    // === NEW WEAPON SPAWNING FIELDS ===
    [Header("Weapon Setup")]
    [Tooltip("Assign your 3 weapon prefabs here")]
    [SerializeField] private GameObject[] weaponPrefabs;

    [Tooltip("Assign the 3 scene positions where weapons should spawn")]
    [SerializeField] private Transform[] weaponSpawnPoints;

    // Internal array to keep track of the spawned instances on the floor
    private GameObject[] spawnedWeapons;
    // ==================================

    [HideInInspector] public UnityEvent<int> onWaveStarted;
    [HideInInspector] public UnityEvent onAllWavesComplete;
    [HideInInspector] public UnityEvent<float> onWaveTimerUpdated;

    private int currentWaveIndex = -1;
    private bool isWaveActive = false;
    private float waveTimer;

    // Tracks live aliens to protect mobile CPU performance
    private int activeEnemiesCount = 0;

    private void Awake()
    {
        // Force 60 FPS for smooth mobile gameplay
        Application.targetFrameRate = 60;

        // Initialize our weapon tracking array to match the prefab count
        if (weaponPrefabs != null)
        {
            spawnedWeapons = new GameObject[weaponPrefabs.Length];
        }
    }
    private void Start()
    {
        StartCoroutine(WaveLoop());
    }
    private IEnumerator WaveLoop()
    {
        while (++currentWaveIndex < waves.Count)
        {
            // Respawn the weapons at the exact start of the intermission/break period
            RespawnWeapons();

            // 1. Wait for intermission timer to count down
            yield return StartCoroutine(IntermissionTimer(timeBetweenWaves));

            // 2. Start the wave and spawn the enemies
            StartWave(currentWaveIndex);
            yield return StartCoroutine(SpawnEnemies(waves[currentWaveIndex]));

            // Force game loop to wait until ALL aliens are dead before continuing
            while (activeEnemiesCount > 0)
            {
                yield return new WaitForSeconds(0.2f); // Low overhead mobile polling
            }

            isWaveActive = false;
            Debug.Log($"Wave {currentWaveIndex + 1} Cleared!");
        }

        onAllWavesComplete?.Invoke();
    }
    private IEnumerator IntermissionTimer(float duration)
    {
        waveTimer = duration;
        while (waveTimer > 0f)
        {
            onWaveTimerUpdated?.Invoke(waveTimer);

            // Safe singleton check for UI updates
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateNextWaveTimer(waveTimer);
            }

            waveTimer -= Time.deltaTime;
            yield return null;
        }
        onWaveTimerUpdated?.Invoke(0f);
    }

    private void RespawnWeapons()
    {
        if (weaponPrefabs == null || weaponSpawnPoints == null) return;

        // 1. Clean up old weapons still left on the ground from previous waves
        if (spawnedWeapons != null)
        {
            for (int i = 0; i < spawnedWeapons.Length; i++)
            {
                // If the weapon wasn't picked up by the player, destroy it to avoid clutter
                if (spawnedWeapons[i] != null)
                {
                    Destroy(spawnedWeapons[i]);
                }
            }
        }

        // 2. Spawn the new weapons at your markers
        for (int i = 0; i < weaponPrefabs.Length; i++)
        {
            // Guard checks to ensure array indices line up perfectly safely
            if (i < weaponSpawnPoints.Length && weaponPrefabs[i] != null && weaponSpawnPoints[i] != null)
            {
                Vector3 flatWeaponPos = new Vector3(weaponSpawnPoints[i].position.x, weaponSpawnPoints[i].position.y, 0f);

                // Spawn the prefab and save its reference to our tracking array
                spawnedWeapons[i] = Instantiate(weaponPrefabs[i], flatWeaponPos, Quaternion.identity);
            }
        }
    }
     private void StartWave(int waveIndex)
    {
        isWaveActive = true;
        onWaveStarted?.Invoke(waveIndex);
        Debug.Log($"Wave {waveIndex + 1} started!");
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateWaveDisplay(waveIndex);
        }
    }

    private IEnumerator SpawnEnemies(Wave wave)
    {
        while (GetActiveSpawnPoints().Count == 0)
        {
            yield return null;
        }

        for (int i = 0; i < wave.enemyCount; i++)
        {
            List<Transform> activeSpawns = GetActiveSpawnPoints();

            if (activeSpawns.Count > 0)
            {
                Transform spawnPoint = activeSpawns[Random.Range(0, activeSpawns.Count)];

                // Force the position vector to stay completely flat on Z: 0
                Vector3 flatSpawnPosition = new Vector3(spawnPoint.position.x, spawnPoint.position.y, 0f);

                // Reads the specific alien prefab assigned inside this wave's element configuration
                if (wave.enemyPrefabForThisWave != null)
                {
                    // Changed spawnPoint.position to flatSpawnPosition
                    Instantiate(wave.enemyPrefabForThisWave, flatSpawnPosition, Quaternion.identity);
                }
                else
                {
                    // Changed spawnPoint.position to flatSpawnPosition
                    Instantiate(enemyPrefab, flatSpawnPosition, Quaternion.identity);
                }

                // Track newly spawned enemy
                activeEnemiesCount++;
            }

            yield return new WaitForSeconds(wave.spawnInterval);

            while (GetActiveSpawnPoints().Count == 0)
            {
                yield return null;
            }
        }
    }

    // Public method for Alien Health script to call when it dies
    public void EnemyDefeated()
    {
        activeEnemiesCount--;
    }

    private List<Transform> GetActiveSpawnPoints()
    {
        List<Transform> activeSpawns = new List<Transform>();
        foreach (Transform sp in spawnPoints)
        {
            if (sp.gameObject.activeInHierarchy)
                activeSpawns.Add(sp);
        }
        return activeSpawns;
    }
}
