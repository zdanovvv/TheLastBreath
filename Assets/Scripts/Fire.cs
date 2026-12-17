using UnityEngine;
using System.Collections;

public class Fire : MonoBehaviour
{
    [Header("Kekuatan Api")]
    public float health = 15f;
    public float damagePerHit = 1f;

    [Header("Bahaya")]
    public bool killsPlayer = true;
    public bool countsForWin = true;

    [Header("Efek Visual")]
    public float flickerSpeed = 8f;
    public float flickerAmount = 0f;
    public float minScale = 0.3f;

    [Header("Suara")]
    public AudioClip extinguishSfx;  // suara api padam
    public AudioClip burnLoopSfx;    // suara api menyala (loop)
    [Range(0f, 1f)] public float burnLoopVolume = 0.35f;
    public float burnHearRange = 8f; // sejauh ini api masih terdengar

    [Header("Partikel (opsional)")]
    public ParticleSystem embers;    // percikan bara, child dari api
    public ParticleSystem smoke;     // asap saat padam, child dari api

    private float maxHealth;
    private Vector3 baseScale;
    private SpriteRenderer sr;
    private Collider2D col;
    private bool dying = false;
    private float bottomY;
    private float baseEmission;

    public bool IsDying { get { return dying; } }

    void OnEnable()
    {
        if (!dying) FireSound.Register(this, burnLoopSfx, burnLoopVolume, burnHearRange);
    }

    void OnDisable()
    {
        FireSound.Unregister(this);
    }

    void Start()
    {
        maxHealth = health;
        baseScale = transform.localScale;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        if (sr != null) bottomY = sr.bounds.min.y;
        if (embers != null) baseEmission = embers.emission.rateOverTime.constant;

        if (countsForWin && GameManager.Instance != null)
            GameManager.Instance.RegisterFire();
    }

    void Update()
    {
        if (dying) return;

        float ratio = health / maxHealth;
        float t = Mathf.Lerp(minScale, 1f, ratio);
        float flicker = 1f + Mathf.Sin(Time.time * flickerSpeed) * flickerAmount;
        ApplyScale(baseScale * t * flicker);

        // Percikan makin sedikit seiring api mengecil
        if (embers != null)
        {
            var em = embers.emission;
            em.rateOverTime = baseEmission * ratio;
        }
    }

    void ApplyScale(Vector3 s)
    {
        transform.localScale = s;

        if (sr != null)
        {
            Vector3 p = transform.position;
            p.y += bottomY - sr.bounds.min.y;
            transform.position = p;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (dying) return;

        if (other.GetComponentInParent<WaterProjectile>() != null)
        {
            Destroy(other.gameObject);
            TakeDamage(damagePerHit);
            return;
        }

        if (killsPlayer && other.GetComponentInParent<PlayerController>() != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.Lose();
        }
    }

    void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f) StartCoroutine(Extinguish());
    }

    IEnumerator Extinguish()
    {
        dying = true;
        FireSound.Unregister(this);
        if (col != null) col.enabled = false;
        AudioManager.PlaySfx(extinguishSfx, 0.8f, 0.1f);

        if (countsForWin && GameManager.Instance != null)
            GameManager.Instance.FireExtinguished();

        // Lepas partikel dari api, biar tetap tampil walau objek api dihancurkan
        DetachParticles();

        float duration = 0.4f;
        float time = 0f;
        Vector3 startScale = transform.localScale;

        while (time < duration)
        {
            time += Time.deltaTime;
            float p = time / duration;

            ApplyScale(Vector3.Lerp(startScale, startScale * 0.2f, p));

            if (sr != null)
            {
                Color c = sr.color;
                c.a = 1f - p;
                sr.color = c;
            }
            yield return null;
        }

        Destroy(gameObject);
    }

    void DetachParticles()
    {
        if (embers != null)
        {
            embers.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            embers.transform.SetParent(null, true);
            Destroy(embers.gameObject, 2f);
        }

        if (smoke != null)
        {
            smoke.transform.SetParent(null, true);
            smoke.Play();
            Destroy(smoke.gameObject, 3f);
        }
    }
}