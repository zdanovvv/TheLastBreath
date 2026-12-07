using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static bool IsGameOver;

    [Header("UI")]
    public GameObject losePanel;
    public GameObject winPanel;
    public TMP_Text hintText;

    [Header("Jeda Sebelum Panel")]
    public float loseDelay = 0.8f;       // lama jeda saat kalah
    public float winDelay = 0.5f;        // lama jeda saat menang
    [Range(0.05f, 1f)]
    public float loseSlowMo = 0.3f;      // kecepatan game saat jeda kalah (1 = normal)

    [Header("Panel Kalah")]
    public TMP_Text loseTipText;
    [TextArea(2, 4)] public string[] loseTips;

    [Header("Insight Card (isi berbeda tiap level)")]
    public TMP_Text insightTitleText;
    public TMP_Text insightBodyText;
    public TMP_Text insightMitigationText;
    public string insightTitle = "INSIGHT CARD: FOREST FIRE";
    [TextArea(3, 8)] public string insightBody;
    [TextArea(2, 6)] public string insightMitigation;

    [Header("Tombol")]
    public GameObject nextButton;
    public bool isLastLevel = false;

    [Header("Scene")]
    public string nextScene = "MainMenu";
    public string menuScene = "MainMenu";

    private int firesLeft = 0;
    private bool ended = false;
    private Coroutine hintRoutine;

    void Awake()
    {
        Instance = this;
        IsGameOver = false;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (hintText != null) hintText.gameObject.SetActive(false);
    }

    // ===== Dipanggil oleh Fire / BurningTree =====
    public void RegisterFire() { firesLeft++; }
    public void FireExtinguished() { firesLeft = Mathf.Max(0, firesLeft - 1); }
    public bool AllFiresOut { get { return firesLeft <= 0; } }

    // ===== Kondisi kalah =====
    public void Lose()
    {
        if (ended) return;
        ended = true;
        IsGameOver = true;     // kontrol pemain langsung mati

        StartCoroutine(ShowEnd(false));
    }

    // ===== Kondisi menang =====
    public void Win()
    {
        if (ended) return;

        if (!AllFiresOut)
        {
            ShowHint("Padamkan semua api dulu!");
            return;
        }

        ended = true;
        IsGameOver = true;

        StartCoroutine(ShowEnd(true));
    }

    IEnumerator ShowEnd(bool win)
    {
        // 1. jeda singkat: kalah = slow motion, menang = normal
        Time.timeScale = win ? 1f : loseSlowMo;
        yield return new WaitForSecondsRealtime(win ? winDelay : loseDelay);

        // 2. bekukan game, lalu tampilkan panel (panel fade in sendiri lewat WinPanelUI)
        Time.timeScale = 0f;
        HidePlayer();

        if (win)
        {
            if (insightTitleText != null) insightTitleText.text = insightTitle;
            if (insightBodyText != null) insightBodyText.text = insightBody;
            if (insightMitigationText != null) insightMitigationText.text = insightMitigation;
            if (nextButton != null) nextButton.SetActive(!isLastLevel);

            if (winPanel != null) winPanel.SetActive(true);
        }
        else
        {
            if (loseTipText != null && loseTips != null && loseTips.Length > 0)
                loseTipText.text = loseTips[Random.Range(0, loseTips.Length)];

            if (losePanel != null) losePanel.SetActive(true);
        }
    }

    // Player asli disembunyikan, karena panel punya versi UI-nya sendiri
    void HidePlayer()
    {
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) pc.gameObject.SetActive(false);
    }

    void ShowHint(string message)
    {
        if (hintText == null) return;
        if (hintRoutine != null) StopCoroutine(hintRoutine);
        hintRoutine = StartCoroutine(HintRoutine(message));
    }

    IEnumerator HintRoutine(string message)
    {
        hintText.text = message;
        hintText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        hintText.gameObject.SetActive(false);
    }

    // ===== Dipanggil oleh tombol UI =====
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}