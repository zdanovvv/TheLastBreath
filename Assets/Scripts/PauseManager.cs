using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PauseManager : MonoBehaviour
{
    public static bool IsPaused;

    [Header("UI")]
    public GameObject pausePanel;      // panel pause (full screen)
    public GameObject pauseButton;     // tombol pause di kiri atas
    public GameObject settingsPanel;   // opsional, kosongin kalau belum ada

    [Header("Pengaturan")]
    public KeyCode pauseKey = KeyCode.Escape;
    public string menuScene = "MainMenu";
    public float fadeTime = 0.15f;

    private CanvasGroup group;

    void Awake()
    {
        IsPaused = false;
        AudioListener.pause = false;

        if (pausePanel != null)
        {
            group = pausePanel.GetComponent<CanvasGroup>();
            if (group == null) group = pausePanel.AddComponent<CanvasGroup>();
        }
    }

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    void Update()
    {
        // Tombol pause disembunyikan saat menang/kalah
        if (pauseButton != null)
        {
            bool visible = !GameManager.IsGameOver;
            if (pauseButton.activeSelf != visible) pauseButton.SetActive(visible);
        }

        if (GameManager.IsGameOver) return;

        if (Input.GetKeyDown(pauseKey))
        {
            // Esc saat Settings kebuka = tutup Settings dulu
            if (settingsPanel != null && settingsPanel.activeSelf)
                CloseSettings();
            else
                TogglePause();
        }
    }

    public void TogglePause()
    {
        if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (IsPaused || GameManager.IsGameOver) return;

        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            StartCoroutine(FadeIn());
        }
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void Restart()
    {
        ResetState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        ResetState();
        SceneManager.LoadScene(menuScene);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    void ResetState()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    IEnumerator FadeIn()
    {
        if (group == null) yield break;

        group.alpha = 0f;
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;   // tetap jalan walau game dibekukan
            group.alpha = Mathf.Clamp01(t / fadeTime);
            yield return null;
        }
        group.alpha = 1f;
    }
}