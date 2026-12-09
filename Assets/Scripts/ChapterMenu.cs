using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Layar pilih chapter: daftar tombol di kanan, preview di kiri.
public class ChapterMenu : MonoBehaviour
{
    public Image previewImage;           // gambar besar di kiri
    public Button[] chapterButtons;      // urut: Chapter 1, Chapter 2, ...
    public Sprite[] previews;            // gambar preview, urutannya sama dengan tombol

    // warna preview untuk chapter yang belum terbuka (gelap, seperti siluet)
    public Color lockedPreviewColor = new Color(0.12f, 0.12f, 0.12f, 1f);

    // Awake jalan sekali: pasang aksi klik dan sorot ke tiap tombol lewat kode
    void Awake()
    {
        for (int i = 0; i < chapterButtons.Length; i++)
        {
            int chapter = i + 1;         // salinan lokal, wajib untuk loop begini
            Button b = chapterButtons[i];
            if (b == null) continue;

            b.onClick.AddListener(() => Play(chapter));

            // saat kursor menyorot tombol, ganti preview
            EventTrigger trigger = b.GetComponent<EventTrigger>();
            if (trigger == null) trigger = b.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerEnter;
            entry.callback.AddListener((data) => ShowPreview(chapter));
            trigger.triggers.Add(entry);
        }
    }

    // OnEnable jalan setiap kali layar ini dimunculkan
    void OnEnable()
    {
        int unlocked = SaveSystem.UnlockedChapter;

        for (int i = 0; i < chapterButtons.Length; i++)
            StartPanel.SetButton(chapterButtons[i], (i + 1) <= unlocked);

        // awalnya tampilkan preview chapter yang terakhir dimainkan
        ShowPreview(SaveSystem.HasSave ? SaveSystem.LastChapter : 1);
    }

    void Play(int chapter)
    {
        MenuManager.Load(SaveSystem.SceneOf(chapter));
    }

    void ShowPreview(int chapter)
    {
        if (previewImage == null) return;

        int i = chapter - 1;
        if (previews != null && i >= 0 && i < previews.Length && previews[i] != null)
            previewImage.sprite = previews[i];

        bool unlocked = chapter <= SaveSystem.UnlockedChapter;
        previewImage.color = unlocked ? Color.white : lockedPreviewColor;
    }
}