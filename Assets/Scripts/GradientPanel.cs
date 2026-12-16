using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class GradientPanel : MonoBehaviour
{
    public Color color = new Color(0.03f, 0.02f, 0.02f, 1f);
    [Range(0f, 1f)] public float maxAlpha = 0.92f;
    [Range(0f, 1f)] public float solidUntil = 0.35f;   // sampai sini masih pekat
    public bool leftToRight = true;                    // pekat di kiri, memudar ke kanan

    void Awake()
    {
        const int w = 256;
        Texture2D tex = new Texture2D(w, 1, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int i = 0; i < w; i++)
        {
            float t = i / (float)(w - 1);
            if (!leftToRight) t = 1f - t;

            float fade = Mathf.InverseLerp(solidUntil, 1f, t);
            float a = maxAlpha * (1f - Mathf.SmoothStep(0f, 1f, fade));
            tex.SetPixel(i, 0, new Color(color.r, color.g, color.b, a));
        }
        tex.Apply();

        RawImage img = GetComponent<RawImage>();
        img.texture = tex;
        img.color = Color.white;
        img.raycastTarget = false;
    }
}