using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class WaterProjectile : MonoBehaviour
{
    [Header("Lemparan")]
    public float speed = 12f;
    public float maxRange = 6f;
    public float gravityScale = 1.5f;
    public float lifetime = 3f;

    [Header("Damage")]
    public float damage = 1f;          // damage ke pohon terbakar

    private Rigidbody2D rb;
    private Vector2 lastPos;
    private bool hit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        lastPos = transform.position;
        Destroy(gameObject, lifetime);
    }

    // Dipanggil oleh PlayerController
    public void Setup(Vector3 target)
    {
        Vector2 start = transform.position;
        Vector2 dir = (Vector2)target - start;

        if (dir.magnitude > maxRange)
            dir = dir.normalized * maxRange;

        float t = Mathf.Max(dir.magnitude / speed, 0.15f);
        float g = Physics2D.gravity.y * gravityScale;

        Vector2 velocity = new Vector2(dir.x / t, dir.y / t - 0.5f * g * t);
        rb.linearVelocity = velocity;
    }

    void Update()
    {
        Vector2 v = rb.linearVelocity;
        if (v.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    void FixedUpdate()
    {
        if (hit) return;

        Vector2 currentPos = transform.position;
        RaycastHit2D[] hits = Physics2D.LinecastAll(lastPos, currentPos);
        foreach (RaycastHit2D h in hits)
        {
            if (HandleHit(h.collider)) return;
        }
        lastPos = currentPos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!hit) HandleHit(other);
    }

    bool HandleHit(Collider2D c)
    {
        if (c == null) return false;

        // Pohon terbakar: kasih damage, lalu air hancur
        BurningTree tree = c.GetComponentInParent<BurningTree>();
        if (tree != null)
        {
            hit = true;
            tree.TakeDamage(damage);
            Destroy(gameObject);
            return true;
        }

        // Tanah, platform, tembok: air hancur
        if (IsSolidObstacle(c))
        {
            hit = true;
            Destroy(gameObject);
            return true;
        }

        return false;
    }

    bool IsSolidObstacle(Collider2D c)
    {
        if (c.isTrigger) return false;   // api dan finish diurus script masing-masing
        if (c.GetComponentInParent<PlayerController>() != null) return false;
        if (c.GetComponentInParent<WaterProjectile>() != null) return false;
        return true;
    }
}