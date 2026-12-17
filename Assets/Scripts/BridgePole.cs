using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class BridgePole : MonoBehaviour
{
    [Header("Sudut jatuh")]
    public Transform landingPoint;         // opsional: titik tempat ujung tiang harus mendarat
    [Range(0f, 60f)]
    public float slopeAngle = 0f;          // dipakai kalau Landing Point kosong

    [Header("Interaksi")]
    public KeyCode interactKey = KeyCode.E;
    public float interactRange = 1.6f;     // jarak mendatar pemain ke tiang
    public float verticalTolerance = 2.5f; // selisih tinggi yang masih dihitung
    public float holdTime = 1.2f;          // lama E harus ditahan
    public float releaseSpeed = 2f;        // bar turun sekian kali lebih cepat saat E dilepas

    [Header("Prompt (World Space Canvas)")]
    public GameObject promptRoot;          // InteractPrompt
    public GameObject barRoot;             // ProgressBar (latar bar)
    public RectTransform fillRect;         // Fill (isi bar)
    public float promptFadeSpeed = 6f;

    [Header("Efek goyang")]
    public float wobbleAngle = 3f;

    [Header("Jatuh")]
    public float fallAcceleration = 300f;
    public float bounceAngle = 5f;

    [Header("Efek (opsional)")]
    public ParticleSystem dust;
    public AudioClip landSfx;                       // suara saat roboh / mendarat
    [Range(0f, 1f)] public float landVolume = 0.9f;

    private enum State { Standing, Falling, Fallen }
    private State state = State.Standing;

    private Rigidbody2D rb;
    private Transform player;
    private PlayerController playerCtrl;
    private CanvasGroup promptGroup;
    private float progress;
    private float pushDir = 1f;
    private float angle;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        angle = rb.rotation;

        if (promptRoot == null)
            Debug.LogWarning("BridgePole '" + name + "': slot Prompt Root belum diisi.", this);
        if (fillRect == null)
            Debug.LogWarning("BridgePole '" + name + "': slot Fill Rect belum diisi.", this);

        if (promptRoot != null)
        {
            // simpan posisi & rotasi world sebelum dilepas dari parent
            Vector3 savedPos = promptRoot.transform.position;
            Quaternion savedRot = promptRoot.transform.rotation;

            // lepas dari tiang supaya prompt tidak ikut berputar saat tiang roboh
            promptRoot.transform.SetParent(transform.parent, true);

            // paksa balikin ke posisi & rotasi world aslinya biar tidak mental
            promptRoot.transform.position = savedPos;
            promptRoot.transform.rotation = savedRot;

            promptGroup = promptRoot.GetComponent<CanvasGroup>();
            if (promptGroup == null) promptGroup = promptRoot.AddComponent<CanvasGroup>();
            promptGroup.alpha = 0f;
            promptGroup.blocksRaycasts = false;
            promptGroup.interactable = false;
        }

        if (barRoot != null) barRoot.SetActive(false);
    }

    void Start()
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc != null)
        {
            player = pc.transform;
            playerCtrl = pc;
        }
    }

    void Update()
    {
        // setelah mulai roboh, lepas kunci dan sembunyikan prompt
        if (state != State.Standing)
        {
            progress = 0f;
            Release();
            UpdatePrompt(false);
            return;
        }

        bool blocked = GameManager.IsGameOver || PauseManager.IsPaused;

        float dir;
        bool inRange = !blocked && PlayerInRange(out dir);
        dir = inRange ? PushDirection() : 0f;

        if (inRange && Input.GetKey(interactKey))
        {
            pushDir = dir;
            progress += Time.deltaTime / holdTime;

            // karakter dikunci diam dan menghadap tiang selama E ditahan
            if (playerCtrl != null)
                playerCtrl.BeginInteraction(this, PlayerController.InteractionMode.Channel, transform);
        }
        else
        {
            progress -= Time.deltaTime * releaseSpeed / holdTime;
            Release();
        }
        progress = Mathf.Clamp01(progress);

        UpdatePrompt(inRange);

        if (progress >= 1f)
        {
            Release();
            StartCoroutine(Fall(pushDir));
        }
    }

    void FixedUpdate()
    {
        if (state != State.Standing) return;

        // goyang makin kuat seiring bar terisi
        angle = Mathf.Sin(Time.time * 40f) * wobbleAngle * progress;
        rb.MoveRotation(angle);
    }

    // ===== Kunci karakter =====
    void Release()
    {
        if (playerCtrl != null) playerCtrl.EndInteraction(this);
    }

    void OnDisable()
    {
        Release();
    }

    // ===== Pengecekan pemain =====
    bool PlayerInRange(out float dir)
    {
        dir = 0f;
        if (player == null || !player.gameObject.activeInHierarchy) return false;

        Vector2 d = player.position - transform.position;
        if (Mathf.Abs(d.x) > interactRange || Mathf.Abs(d.y) > verticalTolerance) return false;

        // kalau ada Landing Point, pemain harus berdiri di sisi yang berlawanan dengannya
        if (landingPoint != null)
        {
            float needed = Mathf.Sign(landingPoint.position.x - transform.position.x);
            float actual = d.x <= 0f ? 1f : -1f;
            if (needed != actual) return false;
        }

        dir = d.x <= 0f ? 1f : -1f;
        return true;
    }

    // arah roboh: menjauhi pemain
    float PushDirection()
    {
        if (player == null) return pushDir;
        return (player.position.x - transform.position.x) <= 0f ? 1f : -1f;
    }

    // ===== Prompt =====
    void UpdatePrompt(bool show)
    {
        if (promptGroup != null)
        {
            float target = show ? 1f : 0f;
            promptGroup.alpha = Mathf.MoveTowards(promptGroup.alpha, target, promptFadeSpeed * Time.unscaledDeltaTime);
        }

        if (barRoot != null)
        {
            bool visible = progress > 0.01f;
            if (barRoot.activeSelf != visible) barRoot.SetActive(visible);
        }

        if (fillRect != null)
            fillRect.anchorMax = new Vector2(progress, 1f);
    }

    // ===== Roboh =====
    float TargetAngle(float dir)
    {
        if (landingPoint != null)
        {
            Vector2 v = landingPoint.position - transform.position;
            return Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg - 90f;
        }
        return dir > 0f ? -(90f - slopeAngle) : (90f - slopeAngle);
    }

    IEnumerator Fall(float dir)
    {
        state = State.Falling;

        if (landingPoint != null)
            dir = Mathf.Sign(landingPoint.position.x - transform.position.x);

        float target = TargetAngle(dir);
        float speed = 0f;

        while (!Mathf.Approximately(angle, target))
        {
            yield return new WaitForFixedUpdate();
            speed += fallAcceleration * Time.fixedDeltaTime;
            angle = Mathf.MoveTowards(angle, target, speed * Time.fixedDeltaTime);
            rb.MoveRotation(angle);
        }

        if (dust != null) dust.Play();
        AudioManager.PlaySfx(landSfx, landVolume, 0.05f);

        // pantulan kecil
        float back = target + (dir > 0f ? bounceAngle : -bounceAngle);
        yield return TweenAngle(target, back, 0.07f);
        yield return TweenAngle(back, target, 0.07f);

        state = State.Fallen;
    }

    IEnumerator TweenAngle(float from, float to, float time)
    {
        float t = 0f;
        while (t < time)
        {
            yield return new WaitForFixedUpdate();
            t += Time.fixedDeltaTime;
            angle = Mathf.Lerp(from, to, t / time);
            rb.MoveRotation(angle);
        }
        angle = to;
        rb.MoveRotation(angle);
    }

    // bantuan visual di Scene: cyan = jangkauan interaksi, hijau = arah ke landing point
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRange);

        SpriteRenderer s = GetComponentInChildren<SpriteRenderer>();
        if (s != null && !Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, s.bounds.size.y);
        }

        if (landingPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, landingPoint.position);
            Gizmos.DrawWireSphere(landingPoint.position, 0.15f);
        }
    }
}