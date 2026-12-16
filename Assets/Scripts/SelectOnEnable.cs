using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class SelectOnEnable : MonoBehaviour
{
    public Selectable first;     // item yang langsung menyala saat menu dibuka

    void OnEnable() { StartCoroutine(Pick()); }

    IEnumerator Pick()
    {
        yield return null;
        if (first != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(first.gameObject);
    }
}