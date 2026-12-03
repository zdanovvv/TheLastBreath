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

    [Header("Insight Card (isi berbeda tiap level)")]
    public TMP_Text insightTitleText;
    public TMP_Text insightBodyText;
    public TMP_Text insightMitigationText;
    public string insightTitle = "INSIGHT CARD: FOREST FIRE";
    [TextArea(3, 8)] public string insightBody;
    [TextArea(2, 6)] public string insightMitigation;

    [Header("Tombol")]
    public GameObject nextButton;     // disembunyikan di level terakhir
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
        IsGameOver = true;
        if (losePanel != null) losePanel.SetActive(true);
        Time.timeScale = 0f;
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

        // Isi Insight Card
        if (insightTitleText != null) insightTitleText.text = insightTitle;
        if (insightBodyText != null) insightBodyText.text = insightBody;
        if (insightMitigationText != null) insightMitigationText.text = insightMitigation;

        if (nextButton != null) nextButton.SetActive(!isLastLevel);

        // Sembunyikan player asli, soalnya di panel sudah ada versi UI-nya
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) pc.gameObject.SetActive(false);

        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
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
}