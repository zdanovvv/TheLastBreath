using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform cam;                       // drag Main Camera
    [Range(0f, 1f)] public float parallax = 0.5f; // 0 = diam, 1 = ikut kamera penuh

    float startX, tileWidth;

    void Start()
    {
        if (cam == null) cam = Camera.main.transform;
        startX = transform.position.x;
        var sr = GetComponent<SpriteRenderer>();
        // lebar SATU tile (bukan seluruh renderer)
        tileWidth = sr.sprite.bounds.size.x * transform.lossyScale.x;
    }

    void LateUpdate()
    {
        float dist = cam.position.x * parallax;
        float wrap = cam.position.x * (1f - parallax);

        transform.position = new Vector3(startX + dist, transform.position.y, transform.position.z);

        if (wrap > startX + tileWidth) startX += tileWidth;
        else if (wrap < startX - tileWidth) startX -= tileWidth;
    }
}