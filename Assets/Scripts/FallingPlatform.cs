using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    public float shakeTime = 0.6f;     // lama goyang sebelum jatuh
    public float shakeAmount = 0.05f;
    public float respawnTime = 3f;     // 0 = nggak muncul lagi

    private Rigidbody2D rb;
    private Vector3 startPos;
    private Quaternion startRot;
    private bool triggered;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = true;
        startPos = transform.position;
        startRot = transform.rotation;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (triggered) return;
        if (c.collider.GetComponentInParent<PlayerController>() == null) return;

        // hanya kalau player berdiri di atasnya
        if (c.transform.position.y > transform.position.y + 0.1f)
            StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        triggered = true;

        float t = 0f;
        while (t < shakeTime)
        {
            t += Time.deltaTime;
            transform.position = startPos + (Vector3)(Random.insideUnitCircle * shakeAmount);
            yield return null;
        }

        transform.position = startPos;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 2f;

        if (respawnTime <= 0f)
        {
            Destroy(gameObject, 5f);
            yield break;
        }

        yield return new WaitForSeconds(respawnTime);

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.SetPositionAndRotation(startPos, startRot);
        triggered = false;
    }
}