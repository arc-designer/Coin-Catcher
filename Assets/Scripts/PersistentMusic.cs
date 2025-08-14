using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class PersistMusic : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] AudioSource src;                
    [SerializeField] AudioClip musicClip;            
    [SerializeField] AudioMixerGroup musicGroup;     
    [SerializeField] bool playOnStart = true;

    void Awake()
    {
       
        var others = FindObjectsOfType<PersistMusic>();
        if (others.Length > 1 && others[0] != this)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);

        
        if (!src) src = GetComponent<AudioSource>();
        if (!src) src = gameObject.AddComponent<AudioSource>();

        src.spatialBlend = 0f; // 2D
        src.loop = true;
        src.playOnAwake = playOnStart;

        if (musicGroup) src.outputAudioMixerGroup = musicGroup;
        if (musicClip && src.clip == null) src.clip = musicClip;

        if (playOnStart && src.clip && !src.isPlaying) src.Play();
    }

    
    public void SetClipAndPlay(AudioClip clip)
    {
        if (!src) return;
        src.clip = clip;
        src.loop = true;
        if (!src.isPlaying) src.Play();
    }

    public void StopMusic()  { if (src) src.Stop(); }
    public void PauseMusic() { if (src) src.Pause(); }
    public void ResumeMusic(){ if (src && !src.isPlaying) src.Play(); }
}
