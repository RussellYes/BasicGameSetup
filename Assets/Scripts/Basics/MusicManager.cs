using UnityEngine;
using UnityEngine.SceneManagement;


public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    private AudioSource musicSource;
    [SerializeField] private bool isRandomMusic;
    // Array to hold music clips for each scene
    [SerializeField] private AudioClip[] sceneMusicClips;
    private AudioClip currentSceneMusic; // Track the current scene's music
    private float musicVolume = 1f; // Default volume

    public float GetMusicVolume()
    {
        return musicVolume;
    }

    private void Awake()
    {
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

        musicSource = GetComponent<AudioSource>();
        if (musicSource == null)
        {
            Debug.Log("MusicManager: No AudioSource found on the GameObject.");
            musicSource = gameObject.AddComponent<AudioSource>(); // Add AudioSource if missing
        }

        // Ensure the AudioSource is enabled
        musicSource.enabled = true;
        musicSource.loop = false; // Stops looping becasue this script handles playlists and looping.

        // Load saved music volume
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f); // Default to 1 if no saved value exists
        musicSource.volume = musicVolume;

        // Subscribe to the sceneLoaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"MusicManager OnSceneLoaded - Music clip found for scene index {scene.buildIndex}.");

        if (!isRandomMusic)
        {
            // Check if the scene index is within the bounds of the array
            if (scene.buildIndex < sceneMusicClips.Length && sceneMusicClips[scene.buildIndex] != null)
            {
                currentSceneMusic = sceneMusicClips[scene.buildIndex];
                PlayMusic(currentSceneMusic);
            }
            else
            {
                Debug.LogWarning($"MusicManager OnSceneLoaded - No music clip found for scene index {scene.buildIndex}.");
            }
        }
        if (isRandomMusic)
        {
            AudioClip randomClip = GetNextRandomSong();
            if (randomClip != null)
            {
                currentSceneMusic = randomClip;
                PlayMusic(currentSceneMusic);
            }
        }

        // Reset music state (unmute and resume)
        MuteMusic(false);
        ResumeMusic();
    }

    private void Update()
    {
        // Check if music has stopped playing and needs to be restarted
        if (!musicSource.isPlaying && musicSource.clip != null)
        {
            HandleMusicCompletion();
        }
    }

    private void HandleMusicCompletion()
    {
        if (!isRandomMusic)
        {
            // For non-random mode, simply replay the same song
            PlayMusic(currentSceneMusic);
        }
        else
        {
            // For random mode, select a new random song that's not the one just played
            AudioClip nextClip = GetNextRandomSong();
            if (nextClip != null)
            {
                currentSceneMusic = nextClip;
                PlayMusic(currentSceneMusic);
            }
        }
    }

    private AudioClip GetNextRandomSong()
    {
        if (sceneMusicClips.Length == 0)
        {
            Debug.LogWarning("MusicManager GetNextRandomSong - No music clips available for random selection.");
            return null;
        }

        // If there's only one song, we have no choice but to play it again
        if (sceneMusicClips.Length == 1)
        {
            return sceneMusicClips[0];
        }

        // Select a random song that's not the current one
        AudioClip nextClip;
        do
        {
            int randomIndex = Random.Range(0, sceneMusicClips.Length);
            nextClip = sceneMusicClips[randomIndex];
        }
        while (nextClip == currentSceneMusic);

        return nextClip;
    }

    public void PlayMusic(AudioClip musicClip)
    {
        if (musicClip == null)
        {
            Debug.LogWarning("MusicManager PlayMusic - Attempted to play a null audio clip.");
            return;
        }

        if (musicSource.isPlaying && musicSource.clip == musicClip) return;

        musicSource.clip = musicClip;
        musicSource.Play();
    }

    public void PlayTestMusic(AudioClip testClip)
    {
        if (testClip == null)
        {
            Debug.LogWarning("MusicManager PlayTestMusic - Attempted to play a null test clip.");
            return;
        }

        // Play the test clip without affecting the current scene music
        musicSource.PlayOneShot(testClip);
    }

    public AudioClip GetCurrentClip()
    {
        return musicSource.clip;
    }

    public void ResumeOriginalMusic(AudioClip originalClip)
    {
        if (originalClip != null)
        {
            musicSource.clip = originalClip;
            musicSource.Play();
        }
    }
    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;

        // Save the music volume to PlayerPrefs
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.Save(); // Ensure the data is saved immediately
    }

    public void MuteMusic(bool mute)
    {
        musicSource.mute = mute;
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }

    public void ResumeMusic()
    {
        musicSource.UnPause();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}