
// File: Assets/Frameworks/UI/ClassicSettingsFramework.cs

using UnityEngine;
using UnityEngine.UI;

public class ClassicSettingsFramework : MonoBehaviour
{
    public static ClassicSettingsFramework Instance { get; private set; }

    [Header("Settings Panel")]
    public GameObject settingsPanel;

    [Header("Audio")]
    public Slider musicSlider;
    public Slider soundSlider;
    public Toggle musicToggle;

    [Header("Graphics")]
    public Dropdown graphicsDropdown;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (musicSlider != null)
            musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);

        if (soundSlider != null)
            soundSlider.value = PlayerPrefs.GetFloat("SoundVolume", 0.8f);

        if (musicToggle != null)
            musicToggle.isOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

        if (graphicsDropdown != null)
            graphicsDropdown.value = PlayerPrefs.GetInt("GraphicsQuality", QualitySettings.GetQualityLevel());
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();

        if (ClassicMusicManager.Instance != null)
            ClassicMusicManager.Instance.SetVolume(value);
    }

    public void SetSoundVolume(float value)
    {
        PlayerPrefs.SetFloat("SoundVolume", value);
        PlayerPrefs.Save();
        AudioListener.volume = value;
    }

    public void SetMusicEnabled(bool enabled)
    {
        PlayerPrefs.SetInt("MusicEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();

        if (ClassicMusicManager.Instance != null)
            ClassicMusicManager.Instance.SetMusicEnabled(enabled);
    }

    public void SetGraphics(int quality)
    {
        QualitySettings.SetQualityLevel(quality);
        PlayerPrefs.SetInt("GraphicsQuality", quality);
        PlayerPrefs.Save();
    }
}
