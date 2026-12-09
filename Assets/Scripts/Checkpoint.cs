using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Checkpoint : MonoBehaviour
{
    public Transform spawnPoint;       // opsional: tempat pemain muncul (kosong = posisi objek ini)
    public bool onlyForward = true;    // checkpoint ke belakang diabaikan

    void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        if (GameManager.Instance == null) return;

        Vector2 p = spawnPoint != null ? (Vector2)spawnPoint.position : (Vector2)transform.position;
        GameManager.Instance.SetCheckpoint(p, onlyForward);
    }

    // hanya kelihatan di editor: kotak hijau = area, titik kuning = tempat muncul
    void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box != null)
        {
            Gizmos.color = new Color(0f, 1f, 0.4f, 0.8f);
            Gizmos.DrawWireCube(box.bounds.center, box.bounds.size);
        }

        Vector3 sp = spawnPoint != null ? spawnPoint.position : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(sp, 0.25f);
    }
}