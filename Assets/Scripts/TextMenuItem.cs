using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(Button))]
public class TextMenuItem : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    public TMP_Text label;
    public Color normalColor = new Color(0.78f, 0.76f, 0.74f);
    public Color highlightColor = new Color(1f, 0.54f, 0.12f);

    [Header("Deskripsi (opsional)")]
    public TMP_Text descriptionText;       // teks kecil di bawah layar
    [TextArea] public string description;

    void Awake()
    {
        if (label == null) label = GetComponentInChildren<TMP_Text>();
    }

    void OnEnable() { SetHighlight(false); }

    // mouse dan keyboard berbagi satu sorotan
    public void OnPointerEnter(PointerEventData e)
    {
        Selectable s = GetComponent<Selectable>();
        if (s != null && s.interactable) s.Select();
    }

    public void OnSelect(BaseEventData e)   { SetHighlight(true); }
    public void OnDeselect(BaseEventData e) { SetHighlight(false); }

    void SetHighlight(bool on)
    {
        if (label != null) label.color = on ? highlightColor : normalColor;
        if (descriptionText != null) descriptionText.text = on ? description : "";
    }
}