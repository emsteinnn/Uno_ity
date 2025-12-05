using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music Clips")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;

    [Header("SFX Clips")]
    public AudioClip cardPlaySound;
    public AudioClip cardDrawSound;
    public AudioClip skipReverseSound;
    public AudioClip wildCardSound;
    public AudioClip unoButtonSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip buttonClickSound;

    void Awake()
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

        // Create audio sources if they don't exist
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }
        
        // Subscribe to scene changes
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDestroy()
    {
        // Unsubscribe from scene changes
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        Debug.Log($"[AudioManager] Scene loaded: {scene.name}");
        PlayMusicForCurrentScene();
    }

    void Start()
    {
        Debug.Log("[AudioManager] Start called");
        Debug.Log($"[AudioManager] Menu Music: {(menuMusic != null ? menuMusic.name : "NULL")}");
        Debug.Log($"[AudioManager] Game Music: {(gameMusic != null ? gameMusic.name : "NULL")}");
        
        // Load volume settings
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // HOTFIX: If all volumes are 0, reset them to defaults
        if (masterVolume == 0f && musicVolume == 0f && sfxVolume == 0f)
        {
            Debug.LogWarning("[AudioManager] All volumes were 0! Resetting to defaults...");
            masterVolume = 1f;
            musicVolume = 0.5f;
            sfxVolume = 0.8f;
            
            // Save the fixed values
            PlayerPrefs.SetFloat("MasterVolume", masterVolume);
            PlayerPrefs.SetFloat("MusicVolume", musicVolume);
            PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
            PlayerPrefs.Save();
        }

        AudioListener.volume = masterVolume;
        if (musicSource != null)
            musicSource.volume = musicVolume;
        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
                
        Debug.Log($"[AudioManager] Volumes set - Master: {masterVolume}, Music: {musicVolume}, SFX: {sfxVolume}");
        
        // Play appropriate music for current scene
        PlayMusicForCurrentScene();
    }
    
    void PlayMusicForCurrentScene()
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Debug.Log($"[AudioManager] Current scene: {sceneName}");
        
        if (sceneName == "Menu" && menuMusic != null)
        {
            Debug.Log("[AudioManager] Playing menu music");
            PlayMusic(menuMusic);
        }
        else if (sceneName == "Game" && gameMusic != null)
        {
            Debug.Log("[AudioManager] Playing game music");
            PlayMusic(gameMusic);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        Debug.Log($"[AudioManager] PlayMusic called with clip: {(clip != null ? clip.name : "NULL")}");
        Debug.Log($"[AudioManager] musicSource exists: {musicSource != null}");
        
        if (musicSource != null && clip != null)
        {
            if (musicSource.clip != clip)
            {
                musicSource.clip = clip;
                musicSource.Play();
                Debug.Log($"[AudioManager] ✓ Now playing: {clip.name}, Volume: {musicSource.volume}, IsPlaying: {musicSource.isPlaying}");
            }
            else
            {
                Debug.Log($"[AudioManager] Already playing: {clip.name}");
            }
        }
        else
        {
            if (musicSource == null) Debug.LogError("[AudioManager] ❌ musicSource is NULL!");
            if (clip == null) Debug.LogError("[AudioManager] ❌ clip is NULL!");
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    // Specific sound effects
    public void PlayCardSound()
    {
        PlaySFX(cardPlaySound);
    }

    public void PlayDrawSound()
    {
        PlaySFX(cardDrawSound);
    }

    public void PlaySkipReverseSound()
    {
        PlaySFX(skipReverseSound);
    }

    public void PlayWildCardSound()
    {
        PlaySFX(wildCardSound);
    }

    public void PlayUnoSound()
    {
        PlaySFX(unoButtonSound);
    }

    public void PlayWinSound()
    {
        PlaySFX(winSound);
    }

    public void PlayLoseSound()
    {
        PlaySFX(loseSound);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound);
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
            musicSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
            sfxSource.volume = volume;
    }
}
