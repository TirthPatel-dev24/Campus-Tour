using UnityEngine;
using UnityEngine.UI;

public class SoundSettingsUI : MonoBehaviour
{
    public GameObject locationMenu;  // Reference to Teleport Menu
    public GameObject soundSettingsPanel; // Reference to Sound Settings Panel
    public Button soundSettingsButton;
    public Button applyButton;
    public Button cancelButton;

    // Audio sliders & toggles
    public Slider bgMusicSlider;
    public Slider footstepsSlider;
    public Toggle bgMusicToggle;
    public Toggle footstepsToggle;

    private AudioSource bgMusicSource; // Background Music Audio Source
    private AudioSource footstepsSource; // Footsteps Audio Source

    private float savedBgMusicVolume;
    private float savedFootstepsVolume;
    private bool savedBgMusicMuted;
    private bool savedFootstepsMuted;

    void Start()
    {
        // Hide sound settings at start
        soundSettingsPanel.SetActive(false);

        // Add button listeners
        soundSettingsButton.onClick.AddListener(OpenSoundSettings);
        applyButton.onClick.AddListener(() => CloseSoundSettings(true));
        cancelButton.onClick.AddListener(() => CloseSoundSettings(false));

        // Find Audio Sources
        AssignAudioSources();

        // Load saved settings AFTER assigning sources
        LoadSoundSettings();
    }

    void AssignAudioSources()
    {
        AudioSource[] audioSources = GameObject.Find("Player").GetComponents<AudioSource>();

        foreach (var source in audioSources)
        {
            if (source.clip != null)
            {
                if (source.clip.name == "BgMusic")
                    bgMusicSource = source;
                else if (source.clip.name == "footsteps")
                    footstepsSource = source;
            }
        }

        // Debug check
        if (bgMusicSource == null || footstepsSource == null)
            Debug.LogError("Audio Sources not found! Make sure your clips are assigned correctly.");
    }

    void OpenSoundSettings()
    {
        locationMenu.SetActive(false);
        soundSettingsPanel.SetActive(true);

        // Reverse logic: If audio is muted, toggle should be ON
        bgMusicSlider.value = bgMusicSource.volume;
        footstepsSlider.value = footstepsSource.volume;
        bgMusicToggle.isOn = !bgMusicSource.mute;  // Invert the toggle logic
        footstepsToggle.isOn = !footstepsSource.mute;  // Invert the toggle logic

        // Save current values in case of cancel
        savedBgMusicVolume = bgMusicSource.volume;
        savedFootstepsVolume = footstepsSource.volume;
        savedBgMusicMuted = bgMusicSource.mute;
        savedFootstepsMuted = footstepsSource.mute;
    }


    void CloseSoundSettings(bool applyChanges)
    {
        if (applyChanges)
        {
            ApplySoundSettings();
            // Close both menus when settings are applied
            soundSettingsPanel.SetActive(false);
            locationMenu.SetActive(false);
            LockCursor(true);
        }
        else
        {
            // Revert to saved values
            bgMusicSource.volume = savedBgMusicVolume;
            footstepsSource.volume = savedFootstepsVolume;
            bgMusicSource.mute = savedBgMusicMuted;
            footstepsSource.mute = savedFootstepsMuted;

            // Only close Sound Settings and return to Location Menu
            soundSettingsPanel.SetActive(false);
            locationMenu.SetActive(true);
        }
    }


    void ApplySoundSettings()
    {
        // Apply values from UI to audio sources
        bgMusicSource.volume = bgMusicSlider.value;
        footstepsSource.volume = footstepsSlider.value;
        bgMusicSource.mute = !bgMusicToggle.isOn;  // Invert logic
        footstepsSource.mute = !footstepsToggle.isOn;  // Invert logic

        // Save settings
        PlayerPrefs.SetFloat("BgMusicVolume", bgMusicSlider.value);
        PlayerPrefs.SetFloat("FootstepsVolume", footstepsSlider.value);
        PlayerPrefs.SetInt("BgMusicMuted", bgMusicSource.mute ? 1 : 0);
        PlayerPrefs.SetInt("FootstepsMuted", footstepsSource.mute ? 1 : 0);
        PlayerPrefs.Save();
    }


    void LoadSoundSettings()
    {
        if (PlayerPrefs.HasKey("BgMusicVolume"))
        {
            bgMusicSource.volume = PlayerPrefs.GetFloat("BgMusicVolume");
            footstepsSource.volume = PlayerPrefs.GetFloat("FootstepsVolume");
            bgMusicSource.mute = PlayerPrefs.GetInt("BgMusicMuted") == 1;
            footstepsSource.mute = PlayerPrefs.GetInt("FootstepsMuted") == 1;
        }
    }
    void LockCursor(bool shouldLock)
    {
        Cursor.lockState = shouldLock ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !shouldLock;
    }
}
