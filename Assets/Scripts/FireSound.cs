using UnityEngine;
using System.Collections.Generic;

// Suara api yang masih menyala (loop).
// TIDAK perlu ditempel ke objek mana pun: otomatis dibuat saat ada api yang aktif.
//
// Kenapa satu pemutar saja, bukan satu per api?
// Kalau tiap api punya suara sendiri, 3 api berdekatan = 3 suara menumpuk dan jadi berisik.
// Di sini cuma ada SATU suara loop. Volumenya ngikutin api TERDEKAT dari player,
// ditambah sedikit kalau ada api lain di dekat (dibatasi), dan memudar halus saat player menjauh.
public class FireSound : MonoBehaviour
{
    class Entry
    {
        public Transform t;
        public AudioClip clip;
        public float volume;
        public float range;
    }

    static FireSound instance;

    private readonly List<Entry> entries = new List<Entry>();
    private AudioSource src;
    private Transform player;

    // seberapa banyak api lain menambah volume (0 = tidak sama sekali), dan batas maksimalnya
    const float ExtraFireWeight = 0.2f;
    const float MaxBoost = 1.4f;
    const float FadeSpeed = 1.5f;          // kecepatan suara naik/turun per detik

    public static void Register(Component owner, AudioClip clip, float volume, float range)
    {
        if (owner == null || clip == null) return;

        if (instance == null)
        {
            GameObject go = new GameObject("FireSound");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<FireSound>();
            instance.Init();
        }

        Transform t = owner.transform;
        for (int i = 0; i < instance.entries.Count; i++)
            if (instance.entries[i].t == t) return;     // sudah terdaftar

        instance.entries.Add(new Entry { t = t, clip = clip, volume = volume, range = range });
    }

    public static void Unregister(Component owner)
    {
        if (instance == null || owner == null) return;
        Transform t = owner.transform;
        for (int i = instance.entries.Count - 1; i >= 0; i--)
            if (instance.entries[i].t == t) instance.entries.RemoveAt(i);
    }

    void Init()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = true;
        src.spatialBlend = 0f;                          // 2D: volume diatur oleh script ini
        src.volume = 0f;
        src.outputAudioMixerGroup = AudioManager.SfxGroup;   // ikut slider SFX di Settings
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (player == null)
        {
            PlayerController pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) player = pc.transform;
        }

        Vector3 listenerPos = player != null ? player.position
                            : (Camera.main != null ? Camera.main.transform.position : Vector3.zero);

        float best = 0f, sum = 0f, nearest = float.MaxValue;
        AudioClip nearestClip = null;

        for (int i = entries.Count - 1; i >= 0; i--)
        {
            Entry e = entries[i];
            if (e.t == null) { entries.RemoveAt(i); continue; }

            // jarak 2D (sumbu Z kamera diabaikan)
            float d = Vector2.Distance(e.t.position, listenerPos);
            float v = e.volume * Mathf.Clamp01(1f - d / Mathf.Max(e.range, 0.1f));

            sum += v;
            if (v > best) best = v;
            if (d < nearest) { nearest = d; nearestClip = e.clip; }
        }

        float target = best + ExtraFireWeight * (sum - best);
        target = Mathf.Min(target, best * MaxBoost);
        if (PauseManager.IsPaused) target = 0f;

        if (nearestClip != null)
        {
            if (src.clip != nearestClip) { src.clip = nearestClip; src.Play(); }
            else if (!src.isPlaying) src.Play();
        }

        src.volume = Mathf.MoveTowards(src.volume, target, FadeSpeed * dt);

        if (entries.Count == 0 && src.volume <= 0.001f && src.isPlaying)
            src.Stop();
    }
}
