using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

// Layar story: tiap slide = satu gambar + satu kalimat.
// Muncul pelan, ditahan, memudar, lalu slide berikutnya.
// Klik / Space / Enter = lanjut.  Esc = lewati semua.
public class StoryScene : MonoBehaviour
{
    [System.Serializable]
    public class Slide
    {
        public Sprite image;
        [TextArea(2, 5)]
        public string text;
    }

    [Header("Isi")]
    public CanvasGroup content;       // wadah gambar + teks (yang di-fade)
    public Image storyImage;
    public TMP_Text storyText;
    public Slide[] slides;
    public string nextScene = "Level1";

    [Header("Waktu (detik)")]
    public float startDelay = 0.8f;   // jeda gelap sebelum slide pertama
    public float fadeTime = 1f;       // lama muncul / hilang
    public float holdTime = 3f;       // lama slide ditahan
    public float gapTime = 0.6f;      // jeda gelap antar slide

    private bool skipRequested;
    private bool finished;

    IEnumerator Start()
    {
        content.alpha = 0f;
        yield return new WaitForSecondsRealtime(startDelay);

        foreach (Slide s in slides)
        {
            storyImage.sprite = s.image;
            storyImage.enabled = s.image != null;
            storyText.text = s.text;

            yield return Fade(0f, 1f);
            yield return Wait(holdTime);
            yield return Fade(1f, 0f);
            yield return Wait(gapTime);
        }

        Finish();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)
            || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Return))
            skipRequested = true;

        if (Input.GetKeyDown(KeyCode.Escape))
            Finish();
    }

    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            content.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        content.alpha = to;
    }

    // Menunggu, tapi berhenti lebih cepat kalau pemain klik / Space / Enter
    IEnumerator Wait(float seconds)
    {
        float t = 0f;
        skipRequested = false;

        while (t < seconds && !skipRequested)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        skipRequested = false;
    }

    void Finish()
    {
        if (finished) return;
        finished = true;

        StopAllCoroutines();
        MenuManager.Load(nextScene);
    }
}