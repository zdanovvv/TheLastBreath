using UnityEngine;

// Mengurus tombol RETRY dan MAIN MENU di scene GameOver.
public class GameOverScene : MonoBehaviour
{
    public string menuScene = "MainMenu";
    public string fallbackLevel = "Level1";   // dipakai kalau scene ini dibuka langsung untuk tes

    // Tombol RETRY: ulang level dari awal, napas penuh lagi
    public void Retry()
    {
        string level = string.IsNullOrEmpty(GameManager.FailedLevel)
            ? fallbackLevel
            : GameManager.FailedLevel;

        GameManager.ResetDeaths();
        MenuManager.Load(level);
    }

    // Tombol MAIN MENU
    public void BackToMenu()
    {
        GameManager.ResetDeaths();
        MenuManager.Load(menuScene);
    }
}