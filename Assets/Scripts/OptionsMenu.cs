using UnityEngine;

public class OptionsMenu : MonoBehaviour
{
    public GameObject menuButtons;     // wadah tombol utama
    public GameObject optionsPanel;    // wadah opsi
    public GameObject startPanel;      // Continue / Chapters / New Game
    public GameObject chaptersPanel;   // layar pilih chapter
    public GameObject confirmPanel;    // BARU: dialog "ERASE SAVE?"

    void Start()
    {
        ShowMenu();   // mulai dari menu utama
    }

    // Matikan semua panel dulu, lalu nyalakan satu yang diminta
    void HideAll()
    {
        menuButtons.SetActive(false);
        optionsPanel.SetActive(false);
        if (startPanel != null) startPanel.SetActive(false);
        if (chaptersPanel != null) chaptersPanel.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(false);
    }

    public void ShowMenu()     { HideAll(); menuButtons.SetActive(true); }
    public void ShowOptions()  { HideAll(); optionsPanel.SetActive(true); }
    public void ShowStart()    { HideAll(); if (startPanel != null) startPanel.SetActive(true); }
    public void ShowChapters() { HideAll(); if (chaptersPanel != null) chaptersPanel.SetActive(true); }
    public void ShowConfirm()  { HideAll(); if (confirmPanel != null) confirmPanel.SetActive(true); }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        // dari dialog konfirmasi atau layar chapter, Esc kembali ke panel Start
        if ((confirmPanel != null && confirmPanel.activeSelf)
            || (chaptersPanel != null && chaptersPanel.activeSelf))
            ShowStart();
        // dari Start atau Options, Esc kembali ke menu utama
        else if (optionsPanel.activeSelf || (startPanel != null && startPanel.activeSelf))
            ShowMenu();
    }
}