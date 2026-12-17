using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;

// Pemutar efek suara (SFX) buat seluruh game.
// TIDAK perlu ditempel ke objek mana pun: otomatis dibuat saat pertama dipakai,
// dan otomatis lewat grup "SFX" di MainMixer, jadi slider SFX di Settings ikut berfungsi.
public class AudioManager : MonoBehaviour
{
    static AudioManager instance;

    const int PoolSize = 8;                 // maksimal 8 suara bareng
    private AudioSource[] sources;
    private AudioMixerGroup sfxGroup;
    private int next;
    private readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();

    static AudioManager Get()
    {
        if (instance != null) return instance;

        GameObject go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AudioManager>();
        instance.Init();
        return instance;
    }

    void Init()
    {
        // cari grup SFX di MainMixer (Assets/Resources/MainMixer)
        AudioMixerGroup group = null;
        AudioMixer mixer = Resources.Load<AudioMixer>("MainMixer");
        if (mixer != null)
        {
            AudioMixerGroup[] found = mixer.FindMatchingGroups("SFX");
            if (found.Length > 0) group = found[0];
        }
        else
        {
            Debug.LogWarning("AudioManager: MainMixer tidak ketemu di Assets/Resources.");
        }

        sfxGroup = group;

        sources = new AudioSource[PoolSize];
        for (int i = 0; i < PoolSize; i++)
        {
            AudioSource s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;            // 2D: terdengar sama di mana pun
            s.outputAudioMixerGroup = group;
            sources[i] = s;
        }
    }

    // Grup mixer SFX, dipakai skrip suara lain (mis. FireSound) supaya ikut slider SFX
    public static AudioMixerGroup SfxGroup { get { return Get().sfxGroup; } }

    // clip           : suaranya (kosong = tidak melakukan apa-apa)
    // volume         : 0 sampai 1
    // pitchVariance  : 0.1 = nada acak naik/turun sedikit, biar tidak monoton
    // minInterval    : jeda minimal (detik) sebelum suara yang sama boleh bunyi lagi
    public static void PlaySfx(AudioClip clip, float volume = 1f, float pitchVariance = 0f, float minInterval = 0f)
    {
        if (clip == null) return;

        AudioManager m = Get();

        if (minInterval > 0f)
        {
            float last;
            if (m.lastPlayed.TryGetValue(clip, out last) && Time.unscaledTime - last < minInterval)
                return;
            m.lastPlayed[clip] = Time.unscaledTime;
        }

        AudioSource s = m.sources[m.next];
        m.next = (m.next + 1) % PoolSize;

        s.pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
        s.PlayOneShot(clip, volume);
    }
}