using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class UIRaycastDebug : MonoBehaviour
{
    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        var data = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);

        if (results.Count == 0)
        {
            Debug.Log("KLIK: tidak ada UI yang kena");
            return;
        }

        for (int i = 0; i < results.Count; i++)
            Debug.Log("KLIK kena #" + i + ": " + results[i].gameObject.name);
    }
}