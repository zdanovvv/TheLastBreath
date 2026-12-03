using UnityEngine;
using System.Collections;

public class BurningTree : MonoBehaviour
{
    [Header("Sprite")]
    public Sprite healthySprite;       // pohon sehat (muncul setelah api padam)
    public int sortingOrderAfter = 1;  // urutan render pohon setelah padam

    [Header("Kekuatan Api")]
    public float health = 20f;
    public bool killsPlayer = true;
    public bool countsForWin = true;

    [Header("Efek Kena Air")]
    public float shakeAmount = 0.03f;
    public float shakeTime = 0.08f;

    [Header("Partikel (opsional)")]
    public ParticleSystem embers;      // percikan bara, child dari pohon
    public ParticleSystem smoke;       // asap saat padam, child dari pohon

    private SpriteRenderer sr;
    private Vector3 startPos;
    private bool extinguished = false;
    private Coroutine shakeRoutine;
    private float maxHealth;
    private float baseEmission;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;
        maxHealth = health;

        if (embers != null) baseEmission = embers.emission.rateOverTime.constant;

        if (countsForWin && GameManager.Instance != null)
            GameManager.Instance.RegisterFire();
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
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        transform.position = startPos;

        // Ganti jadi pohon sehat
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