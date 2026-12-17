using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class PauseManager : MonoBehaviour
{
    public static bool IsPaused;

    [Header("UI")]
    public GameObject pausePanel;      // panel pause (full screen)
    public GameObject pauseCard;       // boleh kosong (dulu kartu lama)
    public GameObject pauseButton;     // tombol pause di kiri atas (boleh kosong)
    public GameObject settingsPanel;   // panel Options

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

        // Klik mouse saat pause dicek manual (jalan walau sistem klik Unity bermasalah)
        if (IsPaused && Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
            ClickUnderMouse();

        if (GameManager.IsGameOver) return;

        if (Input.GetKeyDown(pauseKey))
        {
            // Esc saat Options kebuka = tutup Options dulu
            if (settingsPanel != null && settingsPanel.activeSelf)
                CloseSettings();
            else
                TogglePause();
        }
    }

    void ClickUnderMouse()
{
    if (EventSystem.current == null || pausePanel == null) return;

    var data = new PointerEventData(EventSystem.current)
    {
        position = Mouse.current.position.ReadValue()
    };
    var hits = new List<RaycastResult>();
    EventSystem.current.RaycastAll(data, hits);

    foreach (var h in hits)
    {
        var b = h.gameObject.GetComponentInParent<Button>();
        if (b == null || !b.transform.IsChildOf(pausePanel.transform)) continue;

        Debug.Log("PAUSE KLIK: " + b.name);

        switch (b.name)
        {
            case "ResumeButton":   Resume();       break;
            case "RestartButton":  Restart();      break;
            case "OptionButton":   OpenSettings(); break;
            case "MainMenuButton": BackToMenu();   break;
            case "Btn_Back":       CloseSettings(); break;
        }
        return;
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

        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseCard != null) pauseCard.SetActive(true);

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
        if (pauseCard != null) pauseCard.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void Restart()
    {
        ResetState();
        if (ScreenFader.Instance != null)
            ScreenFader.Instance.ReloadScene(0.3f);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        ResetState();
        if (ScreenFader.Instance != null)
            ScreenFader.Instance.GoToScene(menuScene, 0.3f);
        else
            SceneManager.LoadScene(menuScene);
    }

    public void OpenSettings()
    {
        if (pauseCard != null) pauseCard.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseCard != null) pauseCard.SetActive(true);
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
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(t / fadeTime);
            yield return null;
        }
        group.alpha = 1f;
    }
}