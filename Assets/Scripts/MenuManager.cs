using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    void Start()
    {
        // BARU: kembali ke menu = hitungan mati mulai dari 0
        GameManager.ResetDeaths();
    }

    // Tombol CONTINUE: lanjut ke chapter terakhir yang dimainkan
    public void ContinueGame()
    {
        Load(SaveSystem.SceneOf(SaveSystem.LastChapter));
    }

    // Tombol NEW GAME: kalau sudah ada progres, tanya dulu
    public void NewGame()
    {
        // OptionsMenu ada di objek yang sama dengan script ini
        OptionsMenu menu = GetComponent<OptionsMenu>();

        if (SaveSystem.HasSave && menu != null)
            menu.ShowConfirm();
        else
            StartNewGame();
    }

    // Tombol YES: hapus progres lalu mulai dari story
    public void StartNewGame()
    {
        SaveSystem.ResetAll();
        Load("Story");
    }

    public void ExitGame()
    {
        Debug.Log("Keluar dari game");
        Application.Quit();
    }

    public static void Load(string sceneName)
    {
        Time.timeScale = 1f;

        if (ScreenFader.Instance != null)
            ScreenFader.Instance.GoToScene(sceneName);   // pakai fade hitam yang sudah ada
        else
            SceneManager.LoadScene(sceneName);
    }
}