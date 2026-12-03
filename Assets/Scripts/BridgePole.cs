using UnityEngine;
using System.Collections;

public class BridgePole : MonoBehaviour
{
    public float pushTime = 0.4f;     // lama harus didorong sebelum rubuh
    public float fallSpeed = 120f;    // derajat per detik

    private float pushTimer;
    private bool falling;

    void OnCollisionStay2D(Collision2D c)
    {
        if (falling) return;
        if (c.collider.GetComponentInParent<PlayerController>() == null) return;

        float dir = Mathf.Sign(transform.position.x - c.transform.position.x); // tiang di kanan player = +1
        float input = Input.GetAxisRaw("Horizontal");

        if (input != 0 && Mathf.Sign(input) == dir)
        {
            pushTimer += Time.deltaTime;
            if (pushTimer >= pushTime) StartCoroutine(Fall(dir));
        }
        else
        {
            pushTimer = 0f;
        }
    }

    IEnumerator Fall(float dir)
    {
        falling = true;
        float target = dir > 0 ? -90f : 90f;   // rubuh menjauhi player
        float angle = 0f;

        while (Mathf.Abs(Mathf.DeltaAngle(angle, target)) > 0.1f)
        {
            angle = Mathf.MoveTowardsAngle(angle, target, fallSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, target);
    }
}