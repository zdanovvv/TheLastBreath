using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Ditempel ke panel yang berisi tombol Continue / Chapters / New Game.
// Tugasnya: meredupkan Continue & Chapters kalau pemain belum pernah main.
public class StartPanel : MonoBehaviour
{
    public Button continueButton;
    public Button chaptersButton;

    // OnEnable jalan setiap kali panel ini dimunculkan
    void OnEnable()
    {
        bool hasSave = SaveSystem.HasSave;
        SetButton(continueButton, hasSave);
        SetButton(chaptersButton, hasSave);
    }

    public static void SetButton(Button b, bool on)
    {
        if (b == null) return;

        b.interactable = on;

        // matikan efek hover supaya tombol redup tidak ikut membesar
        ButtonHoverEffect hover = b.GetComponent<ButtonHoverEffect>();
        if (hover != null) hover.enabled = on;

        // redupkan teksnya
        TMP_Text label = b.GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            Color c = label.color;
            c.a = on ? 1f : 0.3f;
            label.color = c;
        }
    }
}