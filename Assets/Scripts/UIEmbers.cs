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

    [Header("Warna")]
    public Color colorA = new Color(1f, 0.45f, 0.1f, 1f);   // oranye kemerahan
    public Color colorB = new Color(1f, 0.8f, 0.3f, 1f);    // kuning

    class Ember
    {
        public RectTransform rt;
        public Image img;
        public float age, life, speed, phase, baseX;
        public Color color;
    }

    private readonly List<Ember> embers = new List<Ember>();
    private RectTransform area;
    private float spawnTimer;

    void OnEnable()
    {
        area = (RectTransform)transform;
        spawnTimer = 0f;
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
            pos.x = e.baseX + Mathf.Sin(e.age * 2f + e.phase) * sway;
            e.rt.anchoredPosition = pos;

            Color c = e.color;
            c.a = Mathf.Clamp01(1f - t) * Mathf.Clamp01(e.age * 4f);  // muncul halus, hilang pelan
            e.img.color = c;
        }
    }

    void Spawn()
    {
        GameObject go = new GameObject("Ember", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(area, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        float s = Random.Range(sizeRange.x, sizeRange.y);
        rt.sizeDelta = new Vector2(s, s * Random.Range(1f, 2.2f));   // agak memanjang kayak percikan
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        float x = Random.Range(-area.rect.width * 0.5f, area.rect.width * 0.5f);
        float y = -area.rect.height * 0.5f + Random.Range(0f, area.rect.height * 0.3f);
        rt.anchoredPosition = new Vector2(x, y);

        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        Color c = Color.Lerp(colorA, colorB, Random.value);
        c.a = 0f;
        img.color = c;

        embers.Add(new Ember
        {
            rt = rt,
            img = img,
            life = Random.Range(lifeRange.x, lifeRange.y),
            speed = Random.Range(speedRange.x, speedRange.y),
            phase = Random.Range(0f, 6.28f),
            baseX = x,
            color = c
        });
    }
}