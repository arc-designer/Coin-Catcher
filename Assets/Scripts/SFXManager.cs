using UnityEngine;
using UnityEngine.Audio;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance;         

    [Header("Mixer Routing (optional but recommended)")]
    [SerializeField] AudioMixerGroup sfxGroup;  

    [Header("Audio Sources (auto-created if left empty)")]
    public AudioSource bombSource;              
    public AudioSource coinSource;              

    [Header("Clips (use if your sources don't already have clips)")]
    public AudioClip bombClip;
    public AudioClip coinClip;

    void Awake()
    {
        
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

       
        if (!bombSource) bombSource = gameObject.AddComponent<AudioSource>();
        if (!coinSource) coinSource = gameObject.AddComponent<AudioSource>();

        Configure2D(bombSource, bombClip);
        Configure2D(coinSource, coinClip);
    }

    void Configure2D(AudioSource src, AudioClip maybeClip)
    {
        src.playOnAwake = false;
        src.loop = false;
        src.spatialBlend = 0f; // 2D
        if (maybeClip && src.clip == null) src.clip = maybeClip;
        if (sfxGroup) src.outputAudioMixerGroup = sfxGroup;
    }

    public void PlayBombHit()
    {
        if (!bombSource) return;
        if (!bombSource.clip && bombClip) bombSource.clip = bombClip;
        if (bombSource.clip) bombSource.PlayOneShot(bombSource.clip);
    }

    public void PlayCoinHit()
    {
        if (!coinSource) return;
        if (!coinSource.clip && coinClip) coinSource.clip = coinClip;
        if (coinSource.clip) coinSource.PlayOneShot(coinSource.clip);
    }
}
