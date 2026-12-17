using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Pengaturan Ukuran (Scale)")]
    public float hoverScale = 1.15f;   // Membesar saat diarahkan kursor
    public float clickScale = 0.95f;   // Sedikit mengecil saat ditekan
    public float smoothSpeed = 12f;    // Kecepatan transisi animasi

    [Header("Pengaturan Warna Teks")]
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(0.686f, 0.604f, 0.573f); // Warna palet #af9a92
    public Color clickColor = Color.gray;

    [Header("Suara")]
    public AudioClip hoverSfx;
    public AudioClip clickSfx;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private Color targetColor;
    private TMP_Text buttonText;
    private bool isHovered = false;

    void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
        targetColor = normalColor;

        // Otomatis mengambil komponen teks anak di dalam tombol
        buttonText = GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.color = normalColor;
        }
    }

    void Update()
    {
        // Animasi perubahan ukuran secara halus (smooth)
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * smoothSpeed);

        // Animasi perubahan warna secara halus
        if (buttonText != null)
        {
            buttonText.color = Color.Lerp(buttonText.color, targetColor, Time.unscaledDeltaTime * smoothSpeed);
        }
    }

    // Saat kursor masuk ke area tombol
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        AudioManager.PlaySfx(hoverSfx, 0.6f);
        targetScale = originalScale * hoverScale;
        targetColor = hoverColor;
    }

    // Saat kursor keluar dari area tombol
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        targetScale = originalScale;
        targetColor = normalColor;
    }

    // Saat tombol ditekan (klik tahan)
    public void OnPointerDown(PointerEventData eventData)
    {
        AudioManager.PlaySfx(clickSfx, 0.8f);
        targetScale = originalScale * clickScale;
        targetColor = clickColor;
    }

    // Saat klik dilepas
    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = isHovered ? originalScale * hoverScale : originalScale;
        targetColor = isHovered ? hoverColor : normalColor;
    }
}