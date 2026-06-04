using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    [HideInInspector] public static AudioManager Instance;

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        public bool loop = false;
    }

    [Header("Sounds List")]
    public List<Sound> sounds;

    private Dictionary<string, AudioSource> audioSources = new Dictionary<string, AudioSource>();

    private void Awake()
    {
        // Singleton pattern: keeps audio playing across scene changes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Initialize AudioSource components for each sound entry
        foreach (var s in sounds)
        {
            if (s.clip == null)
            {
                Debug.LogWarning($"Sound entry '{s.name}' is missing an Audio Clip asset!");
                continue;
            }

            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.clip = s.clip;
            source.volume = s.volume;
            source.loop = s.loop;

            // CRITICAL MOBILE & PAUSE FIXES:
            // Forces background tracks to keep playing when Time.timeScale = 0f
            source.ignoreListenerPause = true;
            // Prevents hardware-level volume initialization bugs on mobile devices
            source.ignoreListenerVolume = false;

            audioSources[s.name] = source;
        }
    }

    private void Start()
    {
        // Automatically try to kickstart the background music at bootup
        Play("BackgroundMusic");
    }

    public void Play(string soundName)
    {
        if (audioSources.ContainsKey(soundName))
        {
            AudioSource source = audioSources[soundName];

            // If the sound is configured to loop (like BackgroundMusic), use standard Play
            if (source.loop)
            {
                // Prevent restarting the track from the beginning if it's already playing
                if (!source.isPlaying)
                {
                    source.Play();
                }
            }
            else
            {
                // For overlapping gunshots and quick UI sound effects, use PlayOneShot
                source.PlayOneShot(source.clip);
            }
        }
        else
        {
            Debug.LogWarning("Sound not found in AudioManager dictionary: " + soundName);
        }
    }

    public void Stop(string soundName)
    {
        if (audioSources.ContainsKey(soundName))
        {
            audioSources[soundName].Stop();
        }
        else
        {
            Debug.LogWarning("Cannot stop sound. Name not found: " + soundName);
        }
    }
}
