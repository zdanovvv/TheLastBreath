using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public float speed = 3f;
    public float jumpForce = 7f;

    [Header("Kenyamanan Lompat")]
    public float coyoteTime = 0.12f;       // masih bisa lompat sesaat setelah lepas dari tanah
    public float jumpBufferTime = 0.12f;   // space yang agak kecepetan tetap dihitung

    [Header("Mekanik Nembak (Nyembur)")]
    public GameObject waterPrefab;
    public Transform firePoint;
    public float anticipationDelay = 0.2f;
    public float fireRate = 0.08f;
    public float spraySpread = 0.4f;
    public float shootLockTime = 0.2f;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    private bool facingRight = true;
    private float moveInput;
    private float nextFireTime = 0f;
    private float shootLockUntil = 0f;
    private bool needsAnticipation = false;

    // deteksi tanah
    private readonly HashSet<Collider2D> groundContacts = new HashSet<Collider2D>();
    private float lastGroundedTime = -10f;
    private float lastJumpPressTime = -10f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (GameManager.IsGameOver || PauseManager.IsPaused)
        {
            moveInput = 0f;     // berhenti gerak selama jeda
            return;
        }

        // buang collider yang sudah hilang / dimatikan (misal platform yang jatuh)
        groundContacts.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
        isGrounded = groundContacts.Count > 0;
        if (isGrounded) lastGroundedTime = Time.time;

        moveInput = Input.GetAxisRaw("Horizontal");

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool wantShoot = Input.GetMouseButton(0) && !overUI;

        if (anim != null)
        {
            anim.SetBool("isGrounded", isGrounded);
            anim.SetBool("isRun", moveInput != 0);
            anim.SetBool("isShoot", wantShoot);
        }

        if (moveInput > 0 && !facingRight) Flip();
        else if (moveInput < 0 && facingRight) Flip();

        // ===== LOMPAT =====
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
            lastJumpPressTime = Time.time;

        bool canJump = (Time.time - lastGroundedTime) <= coyoteTime && rb.linearVelocity.y <= 0.1f;
        bool jumpRequested = (Time.time - lastJumpPressTime) <= jumpBufferTime;

        if (canJump && jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (anim != null) anim.SetTrigger("jump");

            // cegah lompat ganda
            lastJumpPressTime = -10f;
            lastGroundedTime = -10f;
        }

        // ===== NEMBAK =====
        if (Input.GetMouseButtonDown(0) && !overUI) needsAnticipation = true;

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
    }

    void FixedUpdate()
    {
        if (Time.time >= shootLockUntil)
        {
            rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    // ===== DETEKSI TANAH =====
    // Menyimpan SEMUA collider yang diinjak dari atas. Lepas dari satu collider
    // tidak membuat isGrounded false kalau masih ada yang lain.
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
}