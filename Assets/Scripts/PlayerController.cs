using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float speed = 3f;
    public float jumpForce = 7f;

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

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (GameManager.IsGameOver || PauseManager.IsPaused) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        // Klik di atas UI (tombol pause, dll) nggak dihitung sebagai tembakan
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

        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (anim != null) anim.SetTrigger("jump");
        }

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
    private bool IsGroundContact(Collision2D collision)
    {
        foreach (ContactPoint2D p in collision.contacts)
        {
            if (p.normal.y > 0.5f) return true;
        }
        return false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsGroundContact(collision)) isGrounded = true;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (IsGroundContact(collision)) isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}