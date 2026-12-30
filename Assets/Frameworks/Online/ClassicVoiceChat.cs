
// File: Assets/Frameworks/Online/ClassicVoiceChat.cs

using UnityEngine;
using System;

public class ClassicVoiceChat : MonoBehaviour
{
    public static ClassicVoiceChat Instance { get; private set; }

    [Header("Microphone Settings")]
    public bool microphoneEnabled = true;
    public bool speakerEnabled = true;
    [Range(0f, 1f)]
    public float microphoneVolume = 1f;

    private AudioSource microphoneSource;
    private string microphoneDevice;
    private bool isRecording;

    public bool IsMuted { get; private set; } = true;

    public event Action<bool> OnMuteChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        microphoneSource = gameObject.AddComponent<AudioSource>();
        microphoneSource.loop = true;
    }

    public void StartMicrophone()
    {
        if (!microphoneEnabled || Microphone.devices.Length == 0)
        {
            Debug.LogWarning("CLASSIC MOBILE: Microphone unavailable.");
            return;
        }

        microphoneDevice = Microphone.devices[0];

        if (isRecording)
            return;

        microphoneSource.clip = Microphone.Start(
            microphoneDevice, true, 1, 44100
        );

        microphoneSource.volume = microphoneVolume;
        isRecording = true;
    }

    public void StopMicrophone()
    {
        if (isRecording)
        {
            Microphone.End(microphoneDevice);
            isRecording = false;
        }

        microphoneSource.Stop();
    }

    public void SetMuted(bool muted)
    {
        IsMuted = muted;

        if (muted)
            StopMicrophone();
        else
            StartMicrophone();

        OnMuteChanged?.Invoke(IsMuted);
    }

    public void ToggleMute()
    {
        SetMuted(!IsMuted);
    }

    public void SetSpeakerEnabled(bool enabled)
    {
        speakerEnabled = enabled;
        AudioListener.volume = enabled ? 1f : 0f;
    }

    public void SetMicrophoneVolume(float volume)
    {
        microphoneVolume = Mathf.Clamp01(volume);

        if (microphoneSource != null)
            microphoneSource.volume = microphoneVolume;
    }

    private void OnDestroy()
    {
        StopMicrophone();

        if (Instance == this)
            Instance = null;
    }
}
