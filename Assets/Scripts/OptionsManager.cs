using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class OptionsManager : MonoBehaviour
{
    [Header("Options Menu")]
    public GameObject optionsPanel;

    [Header("Resolution")]
    public TMP_Dropdown resolutionDropdown;
    private Resolution[] resolutions;

    [Header("Display Settings")]
    public Toggle fullscreenToggle;
    public Toggle vsyncToggle;

    [Header("Audio Settings")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public TextMeshProUGUI masterVolumeText;
    public TextMeshProUGUI musicVolumeText;
    public TextMeshProUGUI sfxVolumeText;

    void Start()
    {
        Debug.Log("[OptionsManager] Start called");
        
        SetupResolutions();
        
        // Add listeners BEFORE loading settings to avoid triggering them
        if (resolutionDropdown != null)
        {
            resolutionDropdown.onValueChanged.AddListener(SetResolution);
            Debug.Log("[OptionsManager] Resolution dropdown listener added");
        }
        
        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
            Debug.Log("[OptionsManager] Fullscreen toggle listener added");
        }
        
        if (vsyncToggle != null)
        {
            vsyncToggle.onValueChanged.AddListener(SetVSync);
            Debug.Log("[OptionsManager] VSync toggle listener added");
        }
        
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);

        // Load settings AFTER listeners are added
        LoadSettings();

        // Hide options panel at start
        if (optionsPanel != null)
            optionsPanel.SetActive(false);
    }

    void SetupResolutions()
    {
        if (resolutionDropdown == null) return;

        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height + " @ " + resolutions[i].refreshRateRatio.value.ToString("F0") + "Hz";
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        Debug.Log($"Resolution set to: {resolution.width}x{resolution.height}");
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        Debug.Log($"Fullscreen: {isFullscreen}");
    }

    public void SetVSync(bool isEnabled)
    {
        QualitySettings.vSyncCount = isEnabled ? 1 : 0;
        PlayerPrefs.SetInt("VSync", isEnabled ? 1 : 0);
        Debug.Log($"VSync: {isEnabled}");
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
        if (masterVolumeText != null)
            masterVolumeText.text = Mathf.RoundToInt(volume * 100) + "%";
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        if (musicVolumeText != null)
            musicVolumeText.text = Mathf.RoundToInt(volume * 100) + "%";
        
        // Apply to AudioManager
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(volume);
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        if (sfxVolumeText != null)
            sfxVolumeText.text = Mathf.RoundToInt(volume * 100) + "%";
        
        // Apply to AudioManager
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(volume);
    }

    void LoadSettings()
    {
        // Load resolution
        if (resolutionDropdown != null && PlayerPrefs.HasKey("ResolutionIndex"))
        {
            int resIndex = PlayerPrefs.GetInt("ResolutionIndex");
            resolutionDropdown.value = resIndex;
        }

        // Load fullscreen
        if (fullscreenToggle != null)
        {
            bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
            fullscreenToggle.isOn = isFullscreen;
            Screen.fullScreen = isFullscreen;
        }

        // Load VSync
        if (vsyncToggle != null)
        {
            bool isVSync = PlayerPrefs.GetInt("VSync", 1) == 1;
            vsyncToggle.isOn = isVSync;
            QualitySettings.vSyncCount = isVSync ? 1 : 0;
        }

        // Load volumes - sync with AudioManager's actual state
        if (masterVolumeSlider != null)
        {
            // Use the current AudioListener volume (AudioManager already initialized this)
            float master = AudioListener.volume;
            masterVolumeSlider.value = master;
            if (masterVolumeText != null)
                masterVolumeText.text = Mathf.RoundToInt(master * 100) + "%";
        }

        if (musicVolumeSlider != null)
        {
            // Read from AudioManager if available
            float music = 0.5f; // default
            if (AudioManager.Instance != null && AudioManager.Instance.musicSource != null)
            {
                music = AudioManager.Instance.musicSource.volume;
            }
            musicVolumeSlider.value = music;
            if (musicVolumeText != null)
                musicVolumeText.text = Mathf.RoundToInt(music * 100) + "%";
        }

        if (sfxVolumeSlider != null)
        {
            // Read from AudioManager if available
            float sfx = 0.8f; // default
            if (AudioManager.Instance != null && AudioManager.Instance.sfxSource != null)
            {
                sfx = AudioManager.Instance.sfxSource.volume;
            }
            sfxVolumeSlider.value = sfx;
            if (sfxVolumeText != null)
                sfxVolumeText.text = Mathf.RoundToInt(sfx * 100) + "%";
        }
    }

    public void ShowOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
            Debug.Log("Options menu opened");
        }
    }

    public void HideOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
            Debug.Log("Options menu closed");
        }
    }

    public void ToggleOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(!optionsPanel.activeSelf);
        }
    }
}
