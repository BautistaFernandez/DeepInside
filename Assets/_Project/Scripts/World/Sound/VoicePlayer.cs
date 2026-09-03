using UnityEngine;

public class VoicePlayer : MonoBehaviour
{
    public static VoicePlayer Instance { get; private set; }

    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private AudioClip[] voiceClips;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Reproduce una línea por su nombre
    public void PlayVoice(string clipName)
    {
        if (voiceSource == null) return;

        foreach (AudioClip clip in voiceClips)
        {
            if (clip != null && clip.name == clipName)
            {
                voiceSource.Stop();
                voiceSource.clip = clip;
                voiceSource.Play();
                return;
            }
        }

        Debug.LogWarning("voiceplayer: no se encontró el clip '" + clipName + "'");
    }

    public void StopVoice()
    {
        if (voiceSource != null) voiceSource.Stop();
    }
}
