using UnityEngine;
using System.Collections;

public class BridgeTree : MonoBehaviour
{
    [Header("Sprite")]
    public SpriteRenderer sr;              // otomatis kalau kosong
    public Sprite[] fallFrames;            // urutan frame roboh, frame TERAKHIR = batang roboh total
    public float frameTime = 0.12f;
    public Vector2 fallenOffset = Vector2.zero;   // geser kecil buat nyamain posisi batang roboh

    [Header("Collider dan Objek")]
    public GameObject fallenCollider;      // anak objek berisi Box Collider 2D untuk batang roboh
    public GameObject stump;               // opsional: tunggul yang muncul setelah roboh

    [Header("Dorong")]
    public float pushTime = 0.5f;          // lama harus didorong sebelum roboh
    public float wobbleAmount = 0.03f;     // goyang saat didorong
    public float creakTime = 0.25f;        // berderit sebelum roboh

    [Header("Efek (opsional)")]
    public ParticleSystem dust;
    public AudioClip landSfx;                       // suara saat roboh / mendarat
    [Range(0f, 1f)] public float landVolume = 0.9f;

    private enum State { Standing, Falling, Fallen }
    private State state = State.Standing;

    private Collider2D standingCollider;
    private Vector3 baseLocalPos;
    private float pushTimer;
    private float pushDir;
    private bool pushedThisStep;

    void Awake()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        standingCollider = GetComponent<Collider2D>();
        baseLocalPos = sr.transform.localPosition;

        if (fallenCollider != null) fallenCollider.SetActive(false);
        if (stump != null) stump.SetActive(false);
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (state != State.Standing) return;
        if (c.collider.GetComponentInParent<PlayerController>() == null) return;

        float dir = Mathf.Sign(transform.position.x - c.transform.position.x);
        float input = Input.GetAxisRaw("Horizontal");

        // hanya dihitung kalau pemain benar-benar menekan ke arah pohon
        if (input != 0f && Mathf.Sign(input) == dir)
        {
            pushedThisStep = true;
            pushDir = dir;
        }
    }

    void FixedUpdate()
    {
        if (state != State.Standing) return;

        if (pushedThisStep)
        {
            pushTimer += Time.fixedDeltaTime;
            Shake(wobbleAmount * Mathf.Clamp01(pushTimer / pushTime));

            if (pushTimer >= pushTime) StartCoroutine(Fall(pushDir));
        }
        else if (pushTimer > 0f)
        {
            // berhenti didorong: goyangannya mereda
            pushTimer = Mathf.Max(0f, pushTimer - Time.fixedDeltaTime * 2f);
            Shake(wobbleAmount * Mathf.Clamp01(pushTimer / pushTime));
            if (pushTimer <= 0f) sr.transform.localPosition = baseLocalPos;
        }

        pushedThisStep = false;
    }

    void Shake(float amount)
    {
        float x = Random.Range(-1f, 1f) * amount;
        sr.transform.localPosition = baseLocalPos + new Vector3(x, 0f, 0f);
    }

    IEnumerator Fall(float dir)
    {
        state = State.Falling;

        // berderit sebentar sebelum roboh
        float t = 0f;
        while (t < creakTime)
        {
            t += Time.deltaTime;
            Shake(wobbleAmount * 1.5f);
            yield return null;
        }
        sr.transform.localPosition = baseLocalPos;

        // sprite batang roboh digambar menghadap kanan, dibalik kalau roboh ke kiri
        sr.flipX = dir < 0f;

        // mainkan frame roboh
        for (int i = 0; i < fallFrames.Length; i++)
        {
            sr.sprite = fallFrames[i];
            yield return new WaitForSeconds(frameTime);
        }

        // geser sedikit biar batang roboh pas di tempatnya
        sr.transform.localPosition = baseLocalPos + new Vector3(fallenOffset.x * dir, fallenOffset.y, 0f);

        // tukar collider: yang tegak mati, yang roboh jadi pijakan
        if (standingCollider != null) standingCollider.enabled = false;

        if (fallenCollider != null)
        {
            if (dir < 0f) Mirror(fallenCollider.transform);
            fallenCollider.SetActive(true);
        }

        if (stump != null)
        {
            if (dir < 0f) Mirror(stump.transform);
            stump.SetActive(true);
        }

        if (dust != null)
        {
            if (dir < 0f) Mirror(dust.transform);
            dust.Play();
        }
        AudioManager.PlaySfx(landSfx, landVolume, 0.05f);

        state = State.Fallen;
    }

    // balik posisi dan arah sebuah objek anak (dipakai kalau roboh ke kiri)
    void Mirror(Transform t)
    {
        Vector3 p = t.localPosition; p.x = -p.x; t.localPosition = p;
        Vector3 s = t.localScale; s.x = -s.x; t.localScale = s;
    }
}