using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public enum InteractionMode { None, Channel, Grab }

    public float speed = 3f;
    public float jumpForce = 7f;

    [Header("Kenyamanan Lompat")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    [Header("Interaksi")]
    public float grabSpeedMultiplier = 0.5f;   // kecepatan jalan saat menggeser batu

    [Header("Mekanik Nembak (Nyembur)")]
    public GameObject waterPrefab;
    public Transform firePoint;
    public float anticipationDelay = 0.2f;
    public float fireRate = 0.08f;
    public float spraySpread = 0.4f;
    public float shootLockTime = 0.2f;

    [Header("Suara")]
    public AudioClip jumpSfx;
    public AudioClip shootSfx;
    public AudioClip landSfx;                 // suara mendarat
    public AudioClip[] footstepSfx;           // isi 2-4 suara langkah, dipilih acak
    public float footstepInterval = 0.32f;    // jeda antar langkah (detik); makin kecil makin cepat

    [Header("Volume suara (0 = hening, 1 = penuh)")]
    [Range(0f, 1f)] public float jumpVolume = 0.8f;
    [Range(0f, 1f)] public float shootVolume = 0.5f;
    [Range(0f, 1f)] public float landVolume = 0.7f;
    [Range(0f, 1f)] public float footstepVolume = 0.25f;

    // ===== Status yang bisa dibaca script lain =====
    public InteractionMode Interaction { get; private set; }
    public bool IsGrounded { get { return isGrounded; } }

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private bool wasGrounded;
    private float fallSpeed;
    private float footstepTimer;
    private int lastFootstep = -1;
    private bool facingRight = true;
    private float moveInput;
    private float nextFireTime = 0f;
    private float shootLockUntil = 0f;
    private bool needsAnticipation = false;
    private bool hasPushParam;
    private object interactionOwner;

    // deteksi tanah
    private readonly HashSet<Collider2D> groundContacts = new HashSet<Collider2D>();
    private float lastGroundedTime = -10f;
    private float lastJumpPressTime = -10f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (anim != null && anim.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter p in anim.parameters)
                if (p.type == AnimatorControllerParameterType.Bool && p.name == "isPush")
                    hasPushParam = true;
        }
    }

    void Update()
    {
        if (GameManager.IsGameOver || PauseManager.IsPaused)
        {
            moveInput = 0f;
            return;
        }

        groundContacts.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
        isGrounded = groundContacts.Count > 0;
        if (isGrounded) lastGroundedTime = Time.time;

        moveInput = Input.GetAxisRaw("Horizontal");

        bool channel = Interaction == InteractionMode.Channel;
        bool grab = Interaction == InteractionMode.Grab;
        bool free = Interaction == InteractionMode.None;

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool wantShoot = free && Input.GetMouseButton(0) && !overUI;

        if (anim != null)
        {
            anim.SetBool("isGrounded", isGrounded);
            anim.SetBool("isRun", moveInput != 0 && !channel && !(grab && hasPushParam));
            anim.SetBool("isShoot", wantShoot);
            if (hasPushParam) anim.SetBool("isPush", grab);
        }

        // hadap: dikunci saat berinteraksi
        if (free)
        {
            if (moveInput > 0 && !facingRight) Flip();
            else if (moveInput < 0 && facingRight) Flip();
        }

        HandleFootsteps(channel, grab);

        // ===== LOMPAT =====
        if (free && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)))
            lastJumpPressTime = Time.time;

        bool canJump = (Time.time - lastGroundedTime) <= coyoteTime && rb.linearVelocity.y <= 0.1f;
        bool jumpRequested = (Time.time - lastJumpPressTime) <= jumpBufferTime;

        if (free && canJump && jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (anim != null) anim.SetTrigger("jump");
            AudioManager.PlaySfx(jumpSfx, jumpVolume, 0.08f);

            lastJumpPressTime = -10f;
            lastGroundedTime = -10f;
        }

        // ===== NEMBAK =====
        if (free && Input.GetMouseButtonDown(0) && !overUI) needsAnticipation = true;

        if (wantShoot && Time.time >= nextFireTime)
        {
            float delay = needsAnticipation ? anticipationDelay : 0f;
            needsAnticipation = false;

            nextFireTime = Time.time + delay + fireRate;
            shootLockUntil = Time.time + delay + shootLockTime;
            StartCoroutine(ShootSequence(delay));
        }
    }

    IEnumerator ShootSequence(float delay)
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (delay > 0f) yield return new WaitForSeconds(delay);

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        mousePos.x += Random.Range(-spraySpread, spraySpread);
        mousePos.y += Random.Range(-spraySpread, spraySpread);

        if (mousePos.x < transform.position.x && facingRight) Flip();
        else if (mousePos.x > transform.position.x && !facingRight) Flip();

        GameObject water = Instantiate(waterPrefab, firePoint.position, Quaternion.identity);
        water.GetComponent<WaterProjectile>().Setup(mousePos);
        AudioManager.PlaySfx(shootSfx, shootVolume, 0.12f, 0.12f);   // jeda minimal 0.12 detik biar tidak berisik
    }

    // ===== Suara langkah dan mendarat =====
    void HandleFootsteps(bool channel, bool grab)
    {
        // mendarat: baru menyentuh tanah setelah jatuh cukup cepat
        if (!isGrounded) fallSpeed = rb.linearVelocity.y;
        if (isGrounded && !wasGrounded && fallSpeed < -3f)
            AudioManager.PlaySfx(landSfx, landVolume, 0.08f);
        wasGrounded = isGrounded;

        // langkah: hanya saat benar-benar bergerak di tanah (tidak saat nabrak tembok)
        bool moving = isGrounded && !channel && Mathf.Abs(rb.linearVelocity.x) > 0.5f;
        if (!moving)
        {
            footstepTimer = 0f;   // langkah pertama langsung bunyi saat mulai jalan
            return;
        }

        footstepTimer -= Time.deltaTime;
        if (footstepTimer > 0f) return;

        footstepTimer = grab ? footstepInterval * 1.6f : footstepInterval;   // lebih lambat saat dorong batu

        if (footstepSfx == null || footstepSfx.Length == 0) return;

        int i = Random.Range(0, footstepSfx.Length);
        if (footstepSfx.Length > 1 && i == lastFootstep) i = (i + 1) % footstepSfx.Length;   // jangan sama dua kali berturut
        lastFootstep = i;

        AudioManager.PlaySfx(footstepSfx[i], footstepVolume, 0.1f);
    }

    void FixedUpdate()
    {
        if (Time.time < shootLockUntil) return;

        float vx = moveInput * speed;
        if (Interaction == InteractionMode.Channel) vx = 0f;
        else if (Interaction == InteractionMode.Grab) vx *= grabSpeedMultiplier;

        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
    }

    // ===== Interaksi (dipanggil oleh tiang, batu, dll) =====
    // faceTarget: objek yang harus dihadap saat interaksi dimulai
    public void BeginInteraction(object owner, InteractionMode mode, Transform faceTarget = null)
    {
        bool isNew = interactionOwner != owner;
        interactionOwner = owner;
        Interaction = mode;

        if (isNew && faceTarget != null) FaceTowards(faceTarget.position.x);
    }

    // hanya pemilik interaksi yang bisa mengakhirinya
    public void EndInteraction(object owner)
    {
        if (interactionOwner != owner) return;
        interactionOwner = null;
        Interaction = InteractionMode.None;
    }

    public void FaceTowards(float worldX)
    {
        if (worldX < transform.position.x && facingRight) Flip();
        else if (worldX > transform.position.x && !facingRight) Flip();
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    // ===== DETEKSI TANAH =====
    private void UpdateContact(Collision2D collision)
    {
        bool fromAbove = false;
        foreach (ContactPoint2D p in collision.contacts)
        {
            if (p.normal.y > 0.5f) { fromAbove = true; break; }
        }

        if (fromAbove) groundContacts.Add(collision.collider);
        else groundContacts.Remove(collision.collider);
    }

    private void OnCollisionEnter2D(Collision2D collision) { UpdateContact(collision); }
    private void OnCollisionStay2D(Collision2D collision)  { UpdateContact(collision); }
    private void OnCollisionExit2D(Collision2D collision)  { groundContacts.Remove(collision.collider); }

        public void Respawn(Vector2 position)
    {
        gameObject.SetActive(true);
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        interactionOwner = null;
        Interaction = InteractionMode.None;
        shootLockUntil = 0f;
        needsAnticipation = false;
        moveInput = 0f;
        groundContacts.Clear();
        lastGroundedTime = -10f;
        lastJumpPressTime = -10f;

        transform.position = position;
        rb.position = position;
        rb.linearVelocity = Vector2.zero;
    }
}