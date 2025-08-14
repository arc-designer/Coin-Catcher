using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class MusicLayer : MonoBehaviour
{
    [Header("Audio Setup")]
    [SerializeField] AudioSource src;                // auto-filled at runtime if left empty
    [SerializeField] AudioClip musicClip;            // assign your BGM here (optional if already on AudioSource)
    [SerializeField] AudioMixerGroup musicGroup;     // drag MainAudioMixer ▸ Music here
    [SerializeField] bool playOnStart = true;        // start playing automatically
    [SerializeField] bool persistAcrossScenes = true;// keep this object when loading new scenes
    [SerializeField] string uniqueTag = "Music";     // tag used to detect duplicates (optional but recommended)

    void Awake()
    {
        // --- Prevent duplicates ---
        // Prefer tag-based check if the object is tagged "Music"
        if (!string.IsNullOrEmpty(uniqueTag) && gameObject.CompareTag(uniqueTag))
        {
            var tagged = GameObject.FindGameObjectsWithTag(uniqueTag);
            if (tagged.Length > 1)
            {
                Destroy(gameObject);
                return;
            }
        }
        else
        {
            // Fallback: ensure only one MusicLayer exists
            var others = FindObjectsOfType<MusicLayer>();
            if (others.Length > 1 && others[0] != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        if (persistAcrossScenes) DontDestroyOnLoad(gameObject);

        // --- Ensure & configure AudioSource ---
        if (!src) src = GetComponent<AudioSource>();
        if (!src) src = gameObject.AddComponent<AudioSource>();

        src.spatialBlend = 0f;           // 2D sound
        src.loop = true;
        src.playOnAwake = playOnStart;

        if (musicGroup) src.outputAudioMixerGroup = musicGroup;

        // Use provided musicClip if AudioSource has none assigned
        if (musicClip && src.clip == null) src.clip = musicClip;

        if (playOnStart && src.clip && !src.isPlaying) src.Play();
    }

    // --- Optional helpers ---
    public void SetClipAndPlay(AudioClip clip, bool loop = true)
    {
        if (!src) return;
        src.clip = clip;
        src.loop = loop;
        if (!src.isPlaying) src.Play();
    }

    public void StopMusic()   { if (src) src.Stop(); }
    public void PauseMusic()  { if (src) src.Pause(); }
    public void ResumeMusic() { if (src && !src.isPlaying) src.Play(); }

    public AudioSource Source => src; // expose if you need advanced control
}
