using UnityEngine;
using System.Collections;

public class BurningTree : MonoBehaviour
{
    [Header("Sprite")]
    public Sprite healthySprite;       // gambar setelah api padam
    public int sortingOrderAfter = 1;  // urutan render pohon setelah padam

    [Header("Animasi Api")]            // BARU
    public Sprite[] burnFrames;        // frame pohon terbakar, urut
    public float frameRate = 8f;       // frame per detik

    [Header("Kekuatan Api")]
    public float health = 20f;
    public bool killsPlayer = true;
    public bool countsForWin = true;

    [Header("Efek Kena Air")]
    public float shakeAmount = 0.03f;
    public float shakeTime = 0.08f;

    [Header("Suara")]
    public AudioClip extinguishSfx;    // suara api padam
    public AudioClip burnLoopSfx;      // suara api menyala (loop)
    [Range(0f, 1f)] public float burnLoopVolume = 0.35f;
    public float burnHearRange = 8f;   // sejauh ini api masih terdengar

    [Header("Partikel (opsional)")]
    public ParticleSystem embers;      // percikan bara, child dari pohon
    public ParticleSystem smoke;       // asap saat padam, child dari pohon

    private SpriteRenderer sr;
    private Vector3 startPos;
    private bool extinguished = false;
    private Coroutine shakeRoutine;
    private float maxHealth;
    private float baseEmission;
    private float timeOffset;          // BARU: supaya tiap pohon tidak berkedip serempak

    void OnEnable()
    {
        if (!extinguished) FireSound.Register(this, burnLoopSfx, burnLoopVolume, burnHearRange);
    }

    void OnDisable()
    {
        FireSound.Unregister(this);
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;
        maxHealth = health;
        timeOffset = Random.value * 10f;   // BARU

        if (embers != null) baseEmission = embers.emission.rateOverTime.constant;

        if (countsForWin && GameManager.Instance != null)
            GameManager.Instance.RegisterFire();
    }

    // BARU: ganti-ganti frame api selama pohon masih terbakar
    void Update()
    {
        if (extinguished || sr == null) return;
        if (burnFrames == null || burnFrames.Length == 0) return;

        int i = (int)((Time.time + timeOffset) * frameRate) % burnFrames.Length;
        sr.sprite = burnFrames[i];
    }

    // Dipanggil oleh WaterProjectile
    public void TakeDamage(float amount)
    {
        if (extinguished) return;

        health -= amount;

        // Bara makin jarang seiring api melemah
        if (embers != null)
        {
            var em = embers.emission;
            em.rateOverTime = baseEmission * Mathf.Clamp01(health / maxHealth);
        }

        if (health <= 0f)
        {
            Extinguish();
            return;
        }

        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(Shake());
    }

    void Extinguish()
    {
        extinguished = true;
        FireSound.Unregister(this);
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        transform.position = startPos;
        AudioManager.PlaySfx(extinguishSfx, 0.8f, 0.1f);

        // Ganti ke gambar setelah padam
        if (sr != null)
        {
            if (healthySprite != null) sr.sprite = healthySprite;
            sr.sortingOrder = sortingOrderAfter;
        }

        // Matikan semua collider supaya bisa dilewatin
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>())
            c.enabled = false;

        // Partikel: bara berhenti, asap keluar
        if (embers != null)
            embers.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (smoke != null)
            smoke.Play();

        if (countsForWin && GameManager.Instance != null)
            GameManager.Instance.FireExtinguished();
    }

    IEnumerator Shake()
    {
        float t = 0f;
        while (t < shakeTime)
        {
            t += Time.deltaTime;
            transform.position = startPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
            yield return null;
        }
        transform.position = startPos;
    }

    void OnCollisionEnter2D(Collision2D c) { CheckPlayer(c.collider); }
    void OnCollisionStay2D(Collision2D c)  { CheckPlayer(c.collider); }

    void CheckPlayer(Collider2D other)
    {
        if (extinguished || !killsPlayer) return;
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.Lose();
        }
    }
}