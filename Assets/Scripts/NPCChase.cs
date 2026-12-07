using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class NPCChase : MonoBehaviour
{
    [Header("Target")]
    public Transform player;               // kosong = dicari otomatis

    [Header("Gerak")]
    public float runSpeed = 4.5f;
    public int direction = 1;              // 1 = lari ke kanan, -1 = ke kiri
    public float acceleration = 20f;

    [Header("Perilaku kejar")]
    public bool startRunning = false;      // true = langsung lari tanpa nunggu pemain dekat
    public float triggerDistance = 7f;     // mulai lari kalau pemain sedekat ini
    public float waitDistance = 14f;       // pemain terlalu jauh: NPC berhenti menunggu
    public bool canBeCaught = true;
    public float catchDistance = 0.8f;     // sedekat ini = tertangkap

    [Header("Lompat otomatis")]
    public float jumpForce = 8f;
    public float lookAhead = 0.7f;         // jarak cek ke depan
    public bool jumpOverGaps = true;
    public float gapCheckDepth = 1.5f;
    public float jumpCooldown = 0.4f;

    [Header("Berhenti")]
    public bool stopAtX = false;
    public float stopX = 100f;

    [Header("Event")]
    public UnityEvent onStartRunning;
    public UnityEvent onCaught;
    public UnityEvent onReachedEnd;

    private enum State { Waiting, Running, Finished, Caught }
    private State state = State.Waiting;

    private Rigidbody2D rb;
    private Collider2D col;
    private Animator anim;
    private Transform playerRoot;
    private bool hasRunParam, hasGroundedParam;
    private bool grounded;
    private bool moving;
    private float nextJumpTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();

        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Start()
    {
        if (player == null)
        {
            PlayerController pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) player = pc.transform;
        }

        // NPC dan pemain tidak saling dorong, tertangkap dihitung lewat jarak
        if (player != null)
        {
            playerRoot = player;
            foreach (Collider2D pcol in player.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(col, pcol, true);
        }

        if (anim != null && anim.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter p in anim.parameters)
            {
                if (p.type != AnimatorControllerParameterType.Bool) continue;
                if (p.name == "isRun") hasRunParam = true;
                if (p.name == "isGrounded") hasGroundedParam = true;
            }
        }

        ApplyFacing();
        if (startRunning) BeginRun();
    }

    void Update()
    {
        if (player == null || state == State.Caught || state == State.Finished) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (state == State.Waiting)
        {
            if (dist <= triggerDistance) BeginRun();
            return;
        }

        // sedang berlari
        if (canBeCaught && dist <= catchDistance)
        {
            Catch();
            return;
        }

        moving = dist <= waitDistance;    // pemain terlalu jauh: NPC menunggu

        if (stopAtX)
        {
            bool reached = direction > 0 ? transform.position.x >= stopX
                                         : transform.position.x <= stopX;
            if (reached) Finish();
        }
    }

    void FixedUpdate()
    {
        grounded = CheckGround();

        float targetVx = (state == State.Running && moving) ? direction * runSpeed : 0f;
        float vx = Mathf.MoveTowards(rb.linearVelocity.x, targetVx, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);

        if (state == State.Running && moving && grounded &&
            Time.time >= nextJumpTime && ShouldJump())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            nextJumpTime = Time.time + jumpCooldown;
        }

        UpdateAnimator();
    }

    // ===== Status =====
    public void BeginRun()
    {
        if (state == State.Running) return;
        state = State.Running;
        moving = true;
        Debug.Log("NPC mulai lari");
        onStartRunning.Invoke();
    }

    void Catch()
    {
        state = State.Caught;
        moving = false;
        Debug.Log("NPC tertangkap!");
        onCaught.Invoke();
    }

    void Finish()
    {
        state = State.Finished;
        moving = false;
        Debug.Log("NPC sampai di tujuan");
        onReachedEnd.Invoke();
    }

    // ===== Deteksi lingkungan =====
    bool ShouldJump()
    {
        Bounds b = col.bounds;

        // 1. ada tembok atau rintangan di depan
        Vector2 wallOrigin = new Vector2(b.center.x + direction * b.extents.x, b.min.y + 0.25f);
        if (HitSolid(wallOrigin, new Vector2(direction, 0f), lookAhead)) return true;

        // 2. ada jurang di depan
        if (jumpOverGaps)
        {
            Vector2 gapOrigin = new Vector2(b.center.x + direction * (b.extents.x + lookAhead), b.min.y + 0.1f);
            if (!HitSolid(gapOrigin, Vector2.down, gapCheckDepth)) return true;
        }

        return false;
    }

    bool CheckGround()
    {
        Bounds b = col.bounds;
        float y = b.min.y + 0.05f;
        return HitSolid(new Vector2(b.min.x + 0.05f, y), Vector2.down, 0.15f)
            || HitSolid(new Vector2(b.max.x - 0.05f, y), Vector2.down, 0.15f);
    }

    // true kalau ada collider padat (bukan trigger, bukan NPC sendiri, bukan pemain)
    bool HitSolid(Vector2 origin, Vector2 dir, float dist)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, dist);
        foreach (RaycastHit2D h in hits)
        {
            if (h.collider == null) continue;
            if (h.collider.isTrigger) continue;
            if (h.collider.transform.IsChildOf(transform)) continue;
            if (playerRoot != null && h.collider.transform.IsChildOf(playerRoot)) continue;
            return true;
        }
        return false;
    }

    // ===== Tampilan =====
    void UpdateAnimator()
    {
        ApplyFacing();
        if (anim == null) return;

        if (hasRunParam) anim.SetBool("isRun", Mathf.Abs(rb.linearVelocity.x) > 0.1f);
        if (hasGroundedParam) anim.SetBool("isGrounded", grounded);
    }

    // sprite dianggap menghadap kanan
    void ApplyFacing()
    {
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (direction >= 0 ? 1f : -1f);
        transform.localScale = s;
    }

    // bantuan visual di Scene: kuning = mulai lari, cyan = menunggu, merah = tertangkap
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerDistance);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, waitDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, catchDistance);

        if (stopAtX)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(new Vector3(stopX, transform.position.y - 3f, 0f),
                            new Vector3(stopX, transform.position.y + 3f, 0f));
        }
    }
}