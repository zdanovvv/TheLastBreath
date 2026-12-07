using UnityEngine;

public class OptionsMenu : MonoBehaviour
{
    public GameObject menuButtons;     // wadah tombol utama
    public GameObject optionsPanel;    // wadah opsi

    void Start()
    {
        ShowMenu();   // mulai dari menu utama
    }

    public void ShowOptions()
    {
        menuButtons.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void ShowMenu()
    {
        optionsPanel.SetActive(false);
        menuButtons.SetActive(true);
    }

    void Update()
    {
        // Esc = sama dengan tombol Back
        if (optionsPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            ShowMenu();
    }
}