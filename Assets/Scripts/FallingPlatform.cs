using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    [Header("Waktu")]
    public float shakeTime = 0.6f;       // lama goyang sebelum jatuh (waktu pemain buat lompat pergi)
    public float shakeAmount = 0.05f;
    public float respawnTime = 3f;       // 0 = tidak muncul lagi

    [Header("Jatuh")]
    public float gravity = 2.5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Collider2D col;
    private Vector3 startPos;
    private Quaternion startRot;
    private bool triggered;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = true;

        startPos = transform.position;
        startRot = transform.rotation;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (triggered) return;
        if (c.collider.GetComponentInParent<PlayerController>() == null) return;

        // hanya kalau pemain berdiri DI ATAS platform, bukan nabrak dari samping
        if (c.transform.position.y > transform.position.y + 0.1f)
            StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        triggered = true;

        // 1. goyang
        float t = 0f;
        while (t < shakeTime)
        {
            t += Time.deltaTime;
            transform.position = startPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
            yield return null;
        }
        transform.position = startPos;

        // 2. jatuh
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravity;

        if (respawnTime <= 0f)
        {
            Destroy(gameObject, 5f);
            yield break;
        }

        // 3. memudar saat jatuh
        float fade = 0f;
        while (fade < respawnTime * 0.5f)
        {
            fade += Time.deltaTime;
            SetAlpha(1f - fade / (respawnTime * 0.5f));
            yield return null;
        }
        SetAlpha(0f);
        yield return new WaitForSeconds(respawnTime * 0.5f);

        // 4. muncul lagi di tempat semula
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.SetPositionAndRotation(startPos, startRot);

        float appear = 0f;
        while (appear < 0.3f)
        {
            appear += Time.deltaTime;
            SetAlpha(appear / 0.3f);
            yield return null;
        }
        SetAlpha(1f);

        triggered = false;
    }

    void SetAlpha(float a)
    {
        if (sr == null) return;
        Color c = sr.color;
        c.a = a;
        sr.color = c;
    }
}