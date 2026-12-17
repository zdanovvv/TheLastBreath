using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static bool IsGameOver;

    [Header("Mati")]
    public bool useCheckpoints = false;       // true = respawn di checkpoint tanpa reload scene
    public float deathDelay = 0.7f;           // jeda sebelum layar menggelap
    [Range(0.05f, 1f)]
    public float deathSlowMo = 0.35f;         // kecepatan game selama jeda (1 = normal)
    public float deathFadeTime = 0.4f;
    public float respawnPause = 0.15f;        // diam sebentar dalam gelap sebelum terang lagi

    [Header("Napas (kalah)")]                 // BARU
    public int maxBreaths = 5;                // jatah mati berturut-turut sebelum kalah
    public string gameOverScene = "GameOver";

    [Header("Menang")]
    public bool completesGame = false;        // centang di level TERAKHIR: menandai game sudah tamat
    public float winDelay = 0.3f;
    public float winFadeTime = 0.8f;

    [Header("Petunjuk")]
    public TMP_Text hintText;                 // "Padamkan semua api dulu!"

    [Header("Scene")]
    public string nextScene = "MainMenu";
    public string menuScene = "MainMenu";
    public bool isLastLevel = false;

    [Header("Suara")]
    public AudioClip deathSfx;
    public AudioClip winSfx;

    // BARU: disimpan static supaya tidak hilang saat scene di-reload
    public static int DeathsInRow = 0;
    public static string FailedLevel = "";    // level yang gagal, dipakai tombol RETRY
    private static string lastSceneName = "";

    private int firesLeft = 0;
    private bool ended = false;
    private Coroutine hintRoutine;

    private PlayerController playerCtrl;
    private Vector2 respawnPoint;

    // BARU: sisa napas (dipakai tampilan napas nanti)
    public int BreathsLeft
    {
        get { return Mathf.Max(0, maxBreaths - DeathsInRow); }
    }

    // BARU: hitungan mati kembali ke 0
    public static void ResetDeaths()
    {
        DeathsInRow = 0;
        lastSceneName = "";
    }

    void Awake()
    {
        Instance = this;
        IsGameOver = false;
        Time.timeScale = 1f;

        // BARU: masuk level yang berbeda dari sebelumnya = hitungan mulai dari 0
        string current = SceneManager.GetActiveScene().name;
        if (current != lastSceneName)
        {
            DeathsInRow = 0;
            lastSceneName = current;
        }
    }

    void Start()
    {
        SaveSystem.EnterScene(SceneManager.GetActiveScene().name);

        if (hintText != null) hintText.gameObject.SetActive(false);

        // posisi awal pemain = checkpoint pertama
        playerCtrl = FindAnyObjectByType<PlayerController>();
        if (playerCtrl != null) respawnPoint = playerCtrl.transform.position;
    }

    // ===== Dipanggil oleh Fire / BurningTree =====
    public void RegisterFire() { firesLeft++; }
    public void FireExtinguished() { firesLeft = Mathf.Max(0, firesLeft - 1); }
    public bool AllFiresOut { get { return firesLeft <= 0; } }

    // ===== Dipanggil oleh Checkpoint =====
    public void SetCheckpoint(Vector2 point, bool onlyForward)
    {
        if (onlyForward && point.x <= respawnPoint.x) return;
        respawnPoint = point;
        DeathsInRow = 0;                    // BARU: checkpoint baru = napas pulih
    }

    // ===== Mati =====
    public void Lose()
    {
        if (ended) return;
        ended = true;
        IsGameOver = true;                  // kontrol pemain langsung mati

        DeathsInRow++;                      // BARU: satu napas habis
        AudioManager.PlaySfx(deathSfx);

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        Time.timeScale = deathSlowMo;
        yield return new WaitForSecondsRealtime(deathDelay);

        // BARU: napas habis semua -> layar kalah
        if (DeathsInRow >= maxBreaths)
        {
            FailedLevel = SceneManager.GetActiveScene().name;
            GoTo(gameOverScene, deathFadeTime);
            yield break;
        }

        // tanpa checkpoint: reload scene seperti biasa
        if (!useCheckpoints || playerCtrl == null)
        {
            GoTo(SceneManager.GetActiveScene().name, deathFadeTime);
            yield break;
        }

        // dengan checkpoint: gelap, pindahkan pemain, terang lagi
        ScreenFader fader = ScreenFader.Instance;
        if (fader != null) yield return fader.FadeOutRoutine(deathFadeTime);

        Time.timeScale = 1f;
        playerCtrl.Respawn(respawnPoint);

        CameraFollow cam = FindAnyObjectByType<CameraFollow>();
        if (cam != null) cam.SnapToTarget();

        yield return new WaitForSecondsRealtime(respawnPause);

        ended = false;
        IsGameOver = false;

        if (fader != null) yield return fader.FadeInRoutine(0.4f);
    }

    // ===== Menang: gelap, lanjut ke level berikutnya =====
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

        if (completesGame) SaveSystem.MarkCompleted();   // main menu jadi berasap
        AudioManager.PlaySfx(winSfx);

        StartCoroutine(WinRoutine());
    }

    IEnumerator WinRoutine()
    {
        yield return new WaitForSecondsRealtime(winDelay);
        GoTo(isLastLevel ? menuScene : nextScene, winFadeTime);
    }

    void GoTo(string sceneName, float fadeTime)
    {
        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.GoToScene(sceneName, fadeTime);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }

    // ===== Petunjuk singkat =====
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

    // ===== Dipakai tombol (kalau masih ada) =====
    public void Retry()      { GoTo(SceneManager.GetActiveScene().name, 0.3f); }
    public void NextLevel()  { GoTo(nextScene, 0.4f); }
    public void BackToMenu() { GoTo(menuScene, 0.4f); }
}