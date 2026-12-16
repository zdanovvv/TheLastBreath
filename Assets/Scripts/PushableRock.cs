using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PushableRock : MonoBehaviour
{
    [Header("Interaksi")]
    public KeyCode interactKey = KeyCode.E;
    public float grabRange = 1.2f;         // jarak dari TEPI batu ke pemain
    public float verticalTolerance = 1.8f;

    [Header("Prompt (opsional, child dari batu)")]
    public GameObject promptRoot;
    public float promptFadeSpeed = 6f;

    [Header("Kalau batu jatuh ke jurang")]
    public bool resetIfFallen = true;
    public float fallY = -15f;

    [Header("Kunci di tujuan (opsional)")]
    public bool lockAtTarget = false;      // true = batu terkunci permanen kalau sudah sampai Lock X
    public float lockX = 0f;               // posisi X (world) batu di tujuan
    public bool pushToRight = true;        // batu didorong ke kanan? (false = ke kiri)

    private bool locked;
    private Rigidbody2D rb;
    private Collider2D col;
    private PlayerController playerCtrl;
    private Rigidbody2D playerRb;
    private CanvasGroup promptGroup;
    private Vector2 startPos;
    private bool grabbed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        startPos = rb.position;

        if (promptRoot != null)
        {
            promptGroup = promptRoot.GetComponent<CanvasGroup>();
            if (promptGroup == null) promptGroup = promptRoot.AddComponent<CanvasGroup>();
            promptGroup.alpha = 0f;
        }

        LockX(true);
    }

    void Start()
    {
        playerCtrl = FindAnyObjectByType<PlayerController>();
        if (playerCtrl != null) playerRb = playerCtrl.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (playerCtrl == null) return;

        // batu jatuh ke jurang: kembali ke tempat awal supaya puzzle tidak macet
        if (resetIfFallen && transform.position.y < fallY)
        {
            Release();
            rb.position = startPos;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // batu sudah di tujuan: tulisan hilang, batu tidak bisa digenggam lagi
        if (locked)
        {
            UpdatePrompt(false);
            return;
        }

        if (lockAtTarget && ReachedTarget())
        {
            LockInPlace();
            UpdatePrompt(false);
            return;
        }

        bool blocked = GameManager.IsGameOver || PauseManager.IsPaused;
        bool inRange = !blocked && PlayerInRange();
        bool holding = inRange && Input.GetKey(interactKey);

        // mulai menggenggam hanya kalau pemain menapak tanah
        if (!grabbed && holding && playerCtrl.IsGrounded) Grab();
        else if (grabbed && (!holding || !playerCtrl.IsGrounded)) Release();

        UpdatePrompt(inRange && !grabbed);
    }

    void FixedUpdate()
    {
        if (grabbed && playerRb != null)
        {
            // batu mengikuti kecepatan jalan pemain (didorong maupun ditarik)
            rb.linearVelocity = new Vector2(playerRb.linearVelocity.x, rb.linearVelocity.y);
        }
    }

    // ===== Kunci di tujuan =====
    bool ReachedTarget()
    {
        return pushToRight ? transform.position.x >= lockX
                           : transform.position.x <= lockX;
    }

    void LockInPlace()
    {
        Release();                 // lepas genggaman dulu (kalau lagi dipegang)
        locked = true;
        LockX(true);               // kunci sumbu X selamanya
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    // ===== Genggam / lepas =====
    void Grab()
    {
        grabbed = true;
        LockX(false);
        playerCtrl.BeginInteraction(this, PlayerController.InteractionMode.Grab, transform);
    }

    void Release()
    {
        if (!grabbed) return;
        grabbed = false;
        LockX(true);
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        if (playerCtrl != null) playerCtrl.EndInteraction(this);
    }

    void OnDisable()
    {
        if (playerCtrl != null) playerCtrl.EndInteraction(this);
    }

    // saat tidak digenggam, batu terkunci di sumbu X (tidak bisa kedorong nggak sengaja)
    void LockX(bool locked)
    {
        rb.constraints = locked
            ? RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX
            : RigidbodyConstraints2D.FreezeRotation;
    }

    bool PlayerInRange()
    {
        Bounds b = col.bounds;
        Vector2 p = playerCtrl.transform.position;

        float edgeDx = Mathf.Max(0f, Mathf.Abs(p.x - b.center.x) - b.extents.x);
        float dy = Mathf.Abs(p.y - b.center.y);

        return edgeDx <= grabRange && dy <= verticalTolerance;
    }

    void UpdatePrompt(bool show)
    {
        if (promptGroup == null) return;
        float target = show ? 1f : 0f;
        promptGroup.alpha = Mathf.MoveTowards(promptGroup.alpha, target, promptFadeSpeed * Time.unscaledDeltaTime);
    }

    void OnDrawGizmosSelected()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c == null) return;

        Gizmos.color = Color.cyan;
        Bounds b = c.bounds;
        Gizmos.DrawWireCube(b.center, new Vector3(b.size.x + grabRange * 2f, verticalTolerance * 2f, 0f));

        // garis kuning = posisi tujuan (Lock X)
        if (lockAtTarget)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(new Vector3(lockX, b.center.y - 3f, 0f), new Vector3(lockX, b.center.y + 3f, 0f));
        }
    }
}