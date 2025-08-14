using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class MusicLayer : MonoBehaviour
{
    [Header("Audio Setup")]
    [SerializeField] AudioSource src;               
    [SerializeField] AudioClip musicClip;            //  BGM 
    [SerializeField] AudioMixerGroup musicGroup;     // drag MainAudioMixer 
    [SerializeField] bool playOnStart = true;        // start playing automatically
    [SerializeField] bool persistAcrossScenes = true;// keep this object when loading new scenes
    [SerializeField] string uniqueTag = "Music";     

    void Awake()
    {
        // --- Prevent duplicates ---
       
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
           
            var others = FindObjectsOfType<MusicLayer>();
            if (others.Length > 1 && others[0] != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        if (persistAcrossScenes) DontDestroyOnLoad(gameObject);

        
        if (!src) src = GetComponent<AudioSource>();
        if (!src) src = gameObject.AddComponent<AudioSource>();

        src.spatialBlend = 0f;           
        src.loop = true;
        src.playOnAwake = playOnStart;

        if (musicGroup) src.outputAudioMixerGroup = musicGroup;

        
        if (musicClip && src.clip == null) src.clip = musicClip;

        if (playOnStart && src.clip && !src.isPlaying) src.Play();
    }

  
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

    public AudioSource Source => src;
}
