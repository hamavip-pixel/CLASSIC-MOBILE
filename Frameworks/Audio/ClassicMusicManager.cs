
using UnityEngine;
using UnityEngine.UI;

public class ClassicMusicManager : MonoBehaviour
{
    public static ClassicMusicManager Instance;

    [Header("Kurdish Music")]
    public AudioClip KurdishLobbyMusic;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float MusicVolume = 0.5f;

    public bool MusicEnabled = true;
    public bool LoopMusic = true;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = LoopMusic;
        audioSource.spatialBlend = 0f;
        audioSource.volume = MusicVolume;
    }

    private void Start()
    {
        LoadSettings();
        PlayKurdishMusic();
    }

    public void PlayKurdishMusic()
    {
        if (KurdishLobbyMusic == null)
        {
            Debug.LogWarning("CLASSIC: Kurdish music file is missing!");
            return;
        }

        audioSource.clip = KurdishLobbyMusic;
        audioSource.loop = LoopMusic;
        audioSource.volume = MusicVolume;

        if (MusicEnabled)
            audioSource.Play();
    }

    public void StopMusic()
    {
        if (audioSource != null)
            audioSource.Stop();
    }

    public void PauseMusic()
    {
        if (audioSource != null)
            audioSource.Pause();
    }

    public void ResumeMusic()
    {
        if (audioSource != null && MusicEnabled)
            audioSource.UnPause();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        if (audioSource != null)
            audioSource.volume = MusicVolume;

        SaveSettings();
    }

    public void SetMusicEnabled(bool enabled)
    {
        MusicEnabled = enabled;

        if (audioSource == null)
            return;

        if (enabled)
        {
            if (!audioSource.isPlaying)
                PlayKurdishMusic();
        }
        else
        {
            audioSource.Stop();
        }

        SaveSettings();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("CLASSIC_MUSIC_VOLUME", MusicVolume);
        PlayerPrefs.SetInt("CLASSIC_MUSIC_ENABLED",
            MusicEnabled ? 1 : 0);

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        MusicVolume = PlayerPrefs.GetFloat(
            "CLASSIC_MUSIC_VOLUME", 0.5f);

        MusicEnabled = PlayerPrefs.GetInt(
            "CLASSIC_MUSIC_ENABLED", 1) == 1;

        if (audioSource != null)
            audioSource.volume = MusicVolume;
    }
}
