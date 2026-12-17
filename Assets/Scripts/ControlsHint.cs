using UnityEngine;
using TMPro;
using System.Collections;

public class ControlsHint : MonoBehaviour
{
    [Header("Tahap 1: Kontrol")]
    public CanvasGroup group;
    public TMP_Text moveText;
    public TMP_Text jumpText;
    public TMP_Text shootText;

    [Header("Tahap 2: Padamkan Api")]
    public CanvasGroup fireGroup;       // FireHint (harus di luar ControlsHint)
    public GameObject targetFire;       // api aktif di scene yang jadi target tutorial

    [Header("Pengaturan")]
    public Color doneColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public float fadeDelay = 1.5f;
    public float fadeDuration = 1f;

    private bool moved, jumped, shot, stage1Done;
    private bool targetWasAssigned;
    private bool hidden;

    void Start()
    {
        targetWasAssigned = (targetFire != null);

        if (fireGroup != null)
        {
            fireGroup.alpha = 0f;
            fireGroup.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Mati atau menang sebelum tutorial selesai: sembunyikan semuanya
        if (GameManager.IsGameOver)
        {
            HideAll();
            return;
        }

        if (stage1Done) return;

        // Lagi pause: jangan hitung input apa pun
        if (PauseManager.IsPaused) return;

        if (!moved && Input.GetAxisRaw("Horizontal") != 0)
        {
            moved = true;
            MarkDone(moveText);
        }

        if (!jumped && (Input.GetKeyDown(KeyCode.W) ||
                        Input.GetKeyDown(KeyCode.UpArrow) ||
                        Input.GetKeyDown(KeyCode.Space)))
        {
            jumped = true;
            MarkDone(jumpText);
        }

        if (!shot && Input.GetMouseButtonDown(0))
        {
            shot = true;
            MarkDone(shootText);
        }

        if (moved && jumped && shot)
        {
            stage1Done = true;
            StartCoroutine(RunStages());
        }
    }

    void HideAll()
    {
        if (hidden) return;
        hidden = true;

        StopAllCoroutines();

        if (group != null) group.alpha = 0f;

        if (fireGroup != null)
        {
            fireGroup.alpha = 0f;
            fireGroup.gameObject.SetActive(false);
        }
    }

    void MarkDone(TMP_Text t)
    {
        if (t == null) return;
        t.color = doneColor;
        t.text = "<s>" + t.text + "</s>";
    }

    IEnumerator RunStages()
    {
        // Tahap 1 selesai: tunggu sebentar, lalu fade (objek tidak dimatikan)
        yield return new WaitForSecondsRealtime(fadeDelay);
        yield return Fade(group, 1f, 0f);

        // Tahap 2: dilewati kalau api target sudah padam atau tidak ada
        if (targetFire == null)
        {
            if (!targetWasAssigned)
                Debug.LogWarning("ControlsHint: Target Fire kosong, tahap 2 dilewati.");
            yield break;
        }
        if (fireGroup == null)
        {
            Debug.LogWarning("ControlsHint: Fire Group kosong, tahap 2 dilewati.");
            yield break;
        }

        fireGroup.gameObject.SetActive(true);
        yield return Fade(fireGroup, 0f, 1f);

        // Tunggu sampai api target padam
        while (targetFire != null)
            yield return null;

        yield return new WaitForSecondsRealtime(0.5f);
        yield return Fade(fireGroup, 1f, 0f);
        fireGroup.gameObject.SetActive(false);
    }

    IEnumerator Fade(CanvasGroup g, float from, float to)
    {
        if (g == null) yield break;

        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            g.alpha = Mathf.Lerp(from, to, time / fadeDuration);
            yield return null;
        }
        g.alpha = to;
    }
}