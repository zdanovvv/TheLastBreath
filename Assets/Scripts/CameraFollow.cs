using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; 
    public float smoothSpeed = 0.125f; 
    public Vector3 offset = new Vector3(0, 2f, -10f); 

    [Header("Batas Kamera")]
    public float minX = -2.67f; // Batas mentok kiri
    public float maxX = 33.67f; // Batas mentok kanan
    public float minY = 0f;     // Batas mentok bawah
    public float maxY = 10f;    // Batas mentok atas

    void FixedUpdate()
    {
        if (target != null)
        {
            // Menghitung target posisi
            Vector3 desiredPosition = target.position + offset;

            // Kunci posisi X agar tidak menyorot void di kiri/kanan level
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);

            // Kunci posisi Y agar tidak bablas ke bawah tanah
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);

            // Pergerakan mulus
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
    }
}