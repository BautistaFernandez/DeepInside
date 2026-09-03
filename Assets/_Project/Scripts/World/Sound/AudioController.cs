using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{
    [Header("Mixer y snapshots")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerSnapshot explorationSnapshot;
    [SerializeField] private AudioMixerSnapshot tensionSnapshot;

    [Header("Referencias")]
    [SerializeField] private VoicePlayer voicePlayer;
    [SerializeField] private AudioSource voiceAudioSource;

    [Header("Ducking")]
    [SerializeField] private float normalMusicVolume = -13f;
    [SerializeField] private float duckedMusicVolume = -25f;
    [SerializeField] private float duckFadeSpeed = 6f;

    [Header("Snapshot transition times")]
    [SerializeField] private float toTensionTime = 2f;
    [SerializeField] private float toExplorationTime = 3f;

    private bool isDucking = false;
    private float targetMusicVolume;

    private void Start()
    {
        targetMusicVolume = normalMusicVolume;

        mixer.SetFloat("MusicVolume", normalMusicVolume);
        if (explorationSnapshot != null) explorationSnapshot.TransitionTo(0.01f);
    }

    private void Update()
    {
        HandleDucking();
        ApplyMusicVolumeFade();
    }

    // Ducking
    private void HandleDucking()
    {
        if (voiceAudioSource == null) return;

        bool voiceIsPlaying = voiceAudioSource.isPlaying;

        if (voiceIsPlaying && !isDucking)
        {
            isDucking = true;
            targetMusicVolume = duckedMusicVolume;
        }
        else if (!voiceIsPlaying && isDucking)
        {
            isDucking = false;
            targetMusicVolume = normalMusicVolume;
        }
    }

    private void ApplyMusicVolumeFade()
    {
        if (!mixer.GetFloat("MusicVolume", out float currentVolume)) return;

        float newVolume = Mathf.Lerp(currentVolume, targetMusicVolume, duckFadeSpeed * Time.deltaTime);
        mixer.SetFloat("MusicVolume", newVolume);
    }

    // Transición de snapshots
    public void TransitionToTension()
    {
        if (tensionSnapshot != null)
            tensionSnapshot.TransitionTo(toTensionTime);
    }

    public void TransitionToExploration()
    {
        if (explorationSnapshot != null)
            explorationSnapshot.TransitionTo(toExplorationTime);
    }

    public void SetNormalMusicVolume(float volume)
    {
        normalMusicVolume = volume;
        if (!isDucking) targetMusicVolume = volume;
    }
}
