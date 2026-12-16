using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIEmbers : MonoBehaviour
{
    [Header("Jumlah")]
    public int maxEmbers = 40;
    public float spawnRate = 14f;          // percikan per detik

    [Header("Bentuk dan gerak")]
    public Vector2 sizeRange = new Vector2(4f, 8f);
    public Vector2 speedRange = new Vector2(70f, 170f);   // piksel per detik
    public Vector2 lifeRange = new Vector2(2f, 4.5f);
    public float sway = 25f;               // goyang kiri-kanan

    [Header("Warna (bara)")]
    public Color colorA = new Color(1f, 0.45f, 0.1f, 1f);   // oranye kemerahan
    public Color colorB = new Color(1f, 0.8f, 0.3f, 1f);    // kuning

    [Header("Setelah tamat (asap)")]
    public bool useSmokeWhenCompleted = true;
    public bool previewSmoke = false;      // centang untuk tes tampilan asap tanpa harus tamat
    public Color smokeColorA = new Color(0.45f, 0.45f, 0.47f, 1f);   // abu gelap
    public Color smokeColorB = new Color(0.72f, 0.72f, 0.74f, 1f);   // abu terang
    public Vector2 smokeSizeRange = new Vector2(14f, 30f);
    public Vector2 smokeSpeedRange = new Vector2(30f, 70f);          // lebih lambat dari bara
    public Vector2 smokeLifeRange = new Vector2(3.5f, 6.5f);         // lebih lama
    public float smokeSway = 45f;          // goyangnya lebih lebar
    public float smokeMaxAlpha = 0.4f;     // asap lebih transparan
    public float smokeGrow = 2.2f;         // asap membesar sampai sekian kali lipat

    class Ember
    {
        public RectTransform rt;
        public Image img;
        public float age, life, speed, phase, baseX, sway, maxAlpha, grow;
        public Color color;
    }

    private readonly List<Ember> embers = new List<Ember>();
    private RectTransform area;
    private float spawnTimer;
    private bool smoke;

    void OnEnable()
    {
        area = (RectTransform)transform;
        spawnTimer = 0f;
        smoke = previewSmoke || (useSmokeWhenCompleted && SaveSystem.GameCompleted);
    }

    void OnDisable()
    {
        foreach (Ember e in embers)
            if (e.rt != null) Destroy(e.rt.gameObject);
        embers.Clear();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;   // tetap jalan walau Time.timeScale = 0

        spawnTimer += dt;
        float interval = 1f / Mathf.Max(spawnRate, 0.1f);
        while (spawnTimer >= interval && embers.Count < maxEmbers)
        {
            spawnTimer -= interval;
            Spawn();
        }
        if (spawnTimer > interval) spawnTimer = interval;

        for (int i = embers.Count - 1; i >= 0; i--)
        {
            Ember e = embers[i];
            e.age += dt;

            if (e.age >= e.life)
            {
                Destroy(e.rt.gameObject);
                embers.RemoveAt(i);
                continue;
            }

            float t = e.age / e.life;
            Vector2 pos = e.rt.anchoredPosition;
            pos.y += e.speed * dt;
            pos.x = e.baseX + Mathf.Sin(e.age * 2f + e.phase) * e.sway;
            e.rt.anchoredPosition = pos;

            // asap membesar pelan-pelan, bara tetap
            if (e.grow > 1f)
                e.rt.localScale = Vector3.one * Mathf.Lerp(1f, e.grow, t);

            Color c = e.color;
            c.a = Mathf.Clamp01(1f - t) * Mathf.Clamp01(e.age * 4f) * e.maxAlpha;  // muncul halus, hilang pelan
            e.img.color = c;
        }
    }

    void Spawn()
    {
        GameObject go = new GameObject(smoke ? "Smoke" : "Ember", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(area, false);

        RectTransform rt = go.GetComponent<RectTransform>();

        Vector2 sizes = smoke ? smokeSizeRange : sizeRange;
        float s = Random.Range(sizes.x, sizes.y);
        // bara memanjang kayak percikan, asap bentuknya hampir kotak
        float stretch = smoke ? Random.Range(0.9f, 1.3f) : Random.Range(1f, 2.2f);
        rt.sizeDelta = new Vector2(s, s * stretch);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        float x = Random.Range(-area.rect.width * 0.5f, area.rect.width * 0.5f);
        float y = -area.rect.height * 0.5f + Random.Range(0f, area.rect.height * 0.3f);
        rt.anchoredPosition = new Vector2(x, y);

        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        Color c = smoke ? Color.Lerp(smokeColorA, smokeColorB, Random.value)
                        : Color.Lerp(colorA, colorB, Random.value);
        c.a = 0f;
        img.color = c;

        Vector2 speeds = smoke ? smokeSpeedRange : speedRange;
        Vector2 lives = smoke ? smokeLifeRange : lifeRange;

        embers.Add(new Ember
        {
            rt = rt,
            img = img,
            life = Random.Range(lives.x, lives.y),
            speed = Random.Range(speeds.x, speeds.y),
            phase = Random.Range(0f, 6.28f),
            baseX = x,
            sway = smoke ? smokeSway : sway,
            maxAlpha = smoke ? smokeMaxAlpha : 1f,
            grow = smoke ? smokeGrow : 1f,
            color = c
        });
    }
}