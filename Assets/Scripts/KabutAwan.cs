using UnityEngine;

public class UIDrift : MonoBehaviour
{
    public float speed = 20f;       // piksel per detik
    public float range = 120f;      // seberapa jauh bergeser bolak-balik

    private RectTransform rt;
    private Vector2 basePos;

    void Awake()
    {
        rt = (RectTransform)transform;
        basePos = rt.anchoredPosition;
    }

    void Update()
    {
        float x = Mathf.Sin(Time.unscaledTime * speed * 0.01f) * range;
        rt.anchoredPosition = basePos + new Vector2(x, 0f);
    }
}