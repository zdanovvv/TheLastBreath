using UnityEngine;
using TMPro;
using System.Collections;

// Layar story: teks muncul pelan di layar hitam, lalu lanjut ke scene berikutnya.
// Klik / Space / Enter = lanjut ke teks berikutnya.  Esc = lewati semua.
public class StoryScene : MonoBehaviour
{
    [Header("Isi")]
    public TMP_Text storyText;
    [TextArea(2, 5)]
    public string[] lines;                 // satu elemen = satu layar teks
    public string nextScene = "Level1";    // scene tujuan setelah story selesai

    [Header("Waktu (detik)")]
    public float startDelay = 0.8f;        // jeda gelap sebelum teks pertama
    public float fadeTime = 1f;            // lama muncul / hilang
    public float holdTime = 2.5f;          // lama teks ditahan
    public float gapTime = 0.6f;           // jeda gelap antar teks

    private bool skipRequested;
    private bool finished;

    IEnumerator Start()
    {
        storyText.alpha = 0f;
        yield return new WaitForSecondsRealtime(startDelay);

        foreach (string line in lines)
        {
            storyText.text = line;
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
            storyText.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        storyText.alpha = to;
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