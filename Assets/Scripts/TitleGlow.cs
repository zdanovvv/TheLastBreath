using UnityEngine;
using TMPro;

public class TitleGlow : MonoBehaviour
{
    public Color colorA = new Color(1f, 0.82f, 0.69f);   // krem
    public Color colorB = new Color(1f, 0.6f, 0.35f);    // oranye
    public float speed = 1.2f;
    public float floatAmount = 4f;

    private TMP_Text text;
    private RectTransform rt;
    private Vector2 basePos;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
        rt = (RectTransform)transform;
        basePos = rt.anchoredPosition;
    }

    void Update()
    {
        float t = Mathf.PerlinNoise(Time.unscaledTime * speed, 0f);
        text.color = Color.Lerp(colorA, colorB, t);
        rt.anchoredPosition = basePos + new Vector2(0f, Mathf.Sin(Time.unscaledTime * 0.8f) * floatAmount);
    }
}