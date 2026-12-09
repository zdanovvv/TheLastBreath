using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    public float fadeInTime = 0.5f;

    private CanvasGroup group;
    private Coroutine fadeRoutine;
    private bool busy;
    public IEnumerator FadeOutRoutine(float time) { return FadeRoutine(1f, time); }
    public IEnumerator FadeInRoutine(float time)  { return FadeRoutine(0f, time); }

    // Dibuat otomatis sebelum scene pertama dimuat
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;

        GameObject go = new GameObject("ScreenFader");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<ScreenFader>();
        Instance.Build();
    }

    void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;                 // di atas semua UI lain

        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 1f;                          // mulai dari hitam

        GameObject black = new GameObject("Black", typeof(RectTransform), typeof(Image));
        black.transform.SetParent(transform, false);

        RectTransform rt = black.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = black.GetComponent<Image>();
        img.color = Color.black;

        SceneManager.sceneLoaded += OnSceneLoaded;
        SetAlpha(1f);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Setiap scene baru: memudar dari hitam ke terang
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        busy = false;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeRoutine(0f, fadeInTime));
    }

    // ===== Dipanggil script lain =====
    public void GoToScene(string sceneName, float fadeOutTime = 0.4f)
    {
        if (busy) return;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        StartCoroutine(GoRoutine(sceneName, fadeOutTime));
    }

    public void ReloadScene(float fadeOutTime = 0.4f)
    {
        GoToScene(SceneManager.GetActiveScene().name, fadeOutTime);
    }

    IEnumerator GoRoutine(string sceneName, float fadeOutTime)
    {
        busy = true;
        yield return FadeRoutine(1f, fadeOutTime);

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator FadeRoutine(float target, float duration)
    {
        float start = group.alpha;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;                 // tetap jalan walau slow motion
            SetAlpha(Mathf.Lerp(start, target, t / duration));
            yield return null;
        }
        SetAlpha(target);
    }

    void SetAlpha(float a)
    {
        group.alpha = a;
        group.blocksRaycasts = a > 0.01f;    // klik diblok selama layar gelap
    }
}