
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ONE script. Put it on an empty object, assign the fields below, done.
public class VirusGame : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text virusTextTMP;
    public Text virusText;

    [Header("Empty A (popups + button) - leave DISABLED in scene")]
    public GameObject groupA;
    public GameObject[] popups;
    public Button removeButton;
    public GameObject flashImage;

    [Header("Empty B (13s) - leave DISABLED in scene")]
    public GameObject groupB;

    [Header("Empty C (10s) - your own object/canvas, leave DISABLED in scene")]
    public GameObject groupC;

    [Header("MCobject + black panel")]
    public RectTransform mc;
    public RectTransform panel;
    public float mcSpeed = 350f;

    [Header("Shapes")]
    public Vector2 spawnInterval = new Vector2(0.8f, 1.6f);
    public float warningTime = 1f;
    public float shapeLifetime = 3f;
    public Vector2 shapeSize = new Vector2(70f, 130f);
    public int shapeHitPercent = 5;

    [Header("Other")]
    public int dropAmount = 100;
    public string loseSceneName = "Lose";

    int percent;
    bool lost;
    bool buttonClicked;
    Image mcImage;
    Coroutine mcFlashRoutine;

    // ---------------------------------------------------------------- setup
    void Start()
    {
        Time.timeScale = 1f;

        if (groupA != null) groupA.SetActive(false);
        if (groupB != null) groupB.SetActive(false);
        if (groupC != null) groupC.SetActive(false);

        if (removeButton != null)
            removeButton.onClick.AddListener(() => buttonClicked = true);

        if (mc == null)
            Debug.LogError("VirusGame: 'mc' is not assigned (drag MCobject in).");

        if (panel == null)
            Debug.LogError("VirusGame: 'panel' is not assigned (drag the black panel in).");

        if (mc != null)
        {
            mcImage = mc.GetComponent<Image>();

            if (mcImage != null)
                mcImage.color = Color.HSVToRGB(
                    Random.value,
                    Random.Range(0.6f, 1f),
                    Random.Range(0.8f, 1f)
                );
        }

        RefreshText();
        StartCoroutine(VirusTick());
        StartCoroutine(Scheduler());
        StartCoroutine(ShapeSpawner());
    }

    // ---------------------------------------------------------------- percent
    IEnumerator VirusTick()
    {
        var wait = new WaitForSeconds(0.4f);

        while (!lost)
        {
            yield return wait;
            AddPercent(1);
        }
    }

    void AddPercent(int amount)
    {
        if (lost) return;

        percent = Mathf.Clamp(percent + amount, 0, 100);
        RefreshText();

        if (percent >= 100)
        {
            lost = true;
            SceneManager.LoadScene(loseSceneName);
        }
    }

    void RefreshText()
    {
        string msg = "DOWNLOADING VIRUS: " + percent + "% READY!";

        if (virusTextTMP != null)
            virusTextTMP.text = msg;

        if (virusText != null)
            virusText.text = msg;
    }

    // ---------------------------------------------------------------- scheduler (one group at a time, random)
    IEnumerator Scheduler()
    {
        yield return new WaitForSeconds(Random.Range(2f, 4f));

        while (!lost)
        {
            var options = new List<int>();

            if (groupA != null) options.Add(0);
            if (groupB != null) options.Add(1);
            if (groupC != null) options.Add(2);

            if (options.Count == 0)
                yield break;

            int pick = options[Random.Range(0, options.Count)];

            if (pick == 0)
                yield return StartCoroutine(RunGroupA());
            else if (pick == 1)
                yield return StartCoroutine(RunGroupB());
            else
                yield return StartCoroutine(RunGroupC());

            yield return new WaitForSeconds(Random.Range(2f, 5f));
        }
    }

    // ---------------------------------------------------------------- group A
    IEnumerator RunGroupA()
    {
        buttonClicked = false;

        foreach (var p in popups)
            if (p != null) p.SetActive(false);

        if (flashImage != null)
            flashImage.SetActive(false);

        groupA.SetActive(true);

        // Enable children one after another, 0.2 - 0.8 seconds apart.
        foreach (var p in popups)
        {
            yield return new WaitForSeconds(Random.Range(0.2f, 0.8f));

            if (buttonClicked)
                break;

            if (p != null)
                p.SetActive(true);
        }

        yield return new WaitUntil(() => buttonClicked);

        // Disable each active popup at its own random time.
        float longest = 0f;

        foreach (var p in popups)
        {
            if (p == null || !p.activeSelf)
                continue;

            float d = Random.Range(0.1f, 0.9f);
            longest = Mathf.Max(longest, d);

            StartCoroutine(DisableAfter(p, d));
        }

        yield return new WaitForSeconds(longest);
        yield return new WaitForSeconds(1.4f);

        // Flash on/off every 0.6 seconds for 2 seconds.
        if (flashImage != null)
        {
            flashImage.SetActive(true);

            float elapsed = 0f;

            while (elapsed < 2f)
            {
                float step = Mathf.Min(0.6f, 2f - elapsed);

                yield return new WaitForSeconds(step);

                elapsed += step;
                flashImage.SetActive(!flashImage.activeSelf);
            }

            flashImage.SetActive(false);
        }

        AddPercent(-dropAmount);
        groupA.SetActive(false);
    }

    IEnumerator DisableAfter(GameObject go, float delay)
    {
        yield return new WaitForSeconds(delay);
        go.SetActive(false);
    }

    // ---------------------------------------------------------------- group B (13s, virus reduction)
    IEnumerator RunGroupB()
    {
        groupB.SetActive(true);

        yield return new WaitForSeconds(13f);

        AddPercent(-dropAmount);
        groupB.SetActive(false);
    }

    // ---------------------------------------------------------------- group C (10s, reduced by 50%)
    IEnumerator RunGroupC()
    {
        groupC.SetActive(true);

        // Random colour for any images inside it.
        foreach (var img in groupC.GetComponentsInChildren<Image>(true))
        {
            img.color = Color.HSVToRGB(
                Random.value,
                Random.Range(0.6f, 1f),
                Random.Range(0.8f, 1f)
            );
        }

        // Changed from 20 seconds to 10 seconds.
        yield return new WaitForSeconds(10f);

        groupC.SetActive(false);
    }

    // ---------------------------------------------------------------- MCobject movement (1 left, 2 right, 3 down, 4 up)
    static bool KeyHeld(int n)
    {
        bool down = false;

#if ENABLE_LEGACY_INPUT_MANAGER
        down |= Input.GetKey(KeyCode.Alpha0 + n)
             || Input.GetKey(KeyCode.Keypad0 + n);
#endif

#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;

        if (k != null)
        {
            switch (n)
            {
                case 1:
                    down |= k.digit1Key.isPressed || k.numpad1Key.isPressed;
                    break;

                case 2:
                    down |= k.digit2Key.isPressed || k.numpad2Key.isPressed;
                    break;

                case 3:
                    down |= k.digit3Key.isPressed || k.numpad3Key.isPressed;
                    break;

                case 4:
                    down |= k.digit4Key.isPressed || k.numpad4Key.isPressed;
                    break;
            }
        }
#endif

        return down;
    }

    void Update()
    {
        if (mc == null || lost)
            return;

        Vector2 dir = Vector2.zero;

        if (KeyHeld(1)) dir.x -= 1;
        if (KeyHeld(2)) dir.x += 1;
        if (KeyHeld(3)) dir.y -= 1;
        if (KeyHeld(4)) dir.y += 1;

        if (dir == Vector2.zero)
            return;

        // Work in the panel's local space.
        Transform space = panel != null ? (Transform)panel : mc.parent;

        float scale = space.lossyScale.x != 0f
            ? mc.lossyScale.x / space.lossyScale.x
            : 1f;

        Vector3 local = space.InverseTransformPoint(mc.position);

        local += (Vector3)(dir.normalized * mcSpeed * Time.deltaTime);

        if (panel != null)
        {
            Vector2 size = mc.rect.size * scale;

            float minX = panel.rect.xMin + size.x * mc.pivot.x;
            float maxX = panel.rect.xMax - size.x * (1f - mc.pivot.x);

            float minY = panel.rect.yMin + size.y * mc.pivot.y;
            float maxY = panel.rect.yMax - size.y * (1f - mc.pivot.y);

            local.x = Mathf.Clamp(local.x, minX, maxX);
            local.y = Mathf.Clamp(local.y, minY, maxY);
        }

        mc.position = space.TransformPoint(local);
    }

    void FlashMC()
    {
        if (mcImage == null)
            return;

        if (mcFlashRoutine != null)
            StopCoroutine(mcFlashRoutine);

        mcFlashRoutine = StartCoroutine(FlashMCRoutine());
    }

    IEnumerator FlashMCRoutine()
    {
        for (float t = 0f; t < 1.5f; t += 0.1f)
        {
            mcImage.enabled = !mcImage.enabled;
            yield return new WaitForSeconds(0.1f);
        }

        mcImage.enabled = true;
    }

    // ---------------------------------------------------------------- shapes with red warning circle
    IEnumerator ShapeSpawner()
    {
        while (!lost)
        {
            yield return new WaitForSeconds(
                Random.Range(spawnInterval.x, spawnInterval.y)
            );

            if (panel != null)
                StartCoroutine(SpawnShape());
        }
    }

    IEnumerator SpawnShape()
    {
        float size = Random.Range(shapeSize.x, shapeSize.y);

        Vector2 limit = panel.rect.size * 0.5f
                      - Vector2.one * size * 0.5f;

        Vector2 pos = new Vector2(
            Random.Range(-limit.x, limit.x),
            Random.Range(-limit.y, limit.y)
        );

        // Red circle warning, 50% transparent.
        Image warn = MakeImage(
            "Warning",
            Shape.Circle,
            new Color(1f, 0f, 0f, 0.5f),
            size,
            pos
        );

        yield return new WaitForSeconds(warningTime);

        Destroy(warn.gameObject);

        // Wait another 3 seconds before the actual shape arrives.
        yield return new WaitForSeconds(3f);

        // Random colour that isn't red.
        Color c = Color.HSVToRGB(
            Random.Range(0.1f, 0.85f),
            Random.Range(0.6f, 1f),
            Random.Range(0.8f, 1f)
        );

        Image shape = MakeImage(
            "Shape",
            RandomShape(),
            c,
            size,
            pos
        );

        for (float t = 0f; t < shapeLifetime; t += Time.deltaTime)
        {
            if (mc != null && Touching(mc, shape.rectTransform))
            {
                AddPercent(shapeHitPercent);
                FlashMC();

                Destroy(shape.gameObject);
                yield break;
            }

            yield return null;
        }

        Destroy(shape.gameObject);
    }

    Image MakeImage(string name, Shape type, Color colour, float size, Vector2 pos)
    {
        var go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image)
        );

        go.transform.SetParent(panel, false);

        var img = go.GetComponent<Image>();

        img.sprite = GetSprite(type);
        img.color = colour;
        img.raycastTarget = false;

        var rt = img.rectTransform;

        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(size, size);
        rt.anchoredPosition = pos;

        if (mc != null)
            mc.SetAsLastSibling();

        return img;
    }

    static bool Touching(RectTransform a, RectTransform b)
    {
        return ToRect(a, 0.7f).Overlaps(ToRect(b, 0.85f));
    }

    static Rect ToRect(RectTransform r, float shrink)
    {
        var c = new Vector3[4];

        r.GetWorldCorners(c);

        float w = (c[2].x - c[0].x) * shrink;
        float h = (c[2].y - c[0].y) * shrink;

        Vector3 centre = (c[0] + c[2]) * 0.5f;

        return new Rect(
            centre.x - w * 0.5f,
            centre.y - h * 0.5f,
            w,
            h
        );
    }

    // ---------------------------------------------------------------- runtime shape sprites (no art needed)
    enum Shape
    {
        Circle,
        Square,
        Triangle,
        Diamond,
        Heart
    }

    static readonly Dictionary<Shape, Sprite> spriteCache =
        new Dictionary<Shape, Sprite>();

    static Shape RandomShape()
    {
        var all = (Shape[])System.Enum.GetValues(typeof(Shape));
        return all[Random.Range(0, all.Length)];
    }

    static Sprite GetSprite(Shape type)
    {
        Sprite s;

        if (spriteCache.TryGetValue(type, out s) && s != null)
            return s;

        const int N = 128;

        var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);

        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        var px = new Color32[N * N];

        for (int y = 0; y < N; y++)
        {
            for (int x = 0; x < N; x++)
            {
                px[y * N + x] = Inside(
                    type,
                    (x + 0.5f) / N,
                    (y + 0.5f) / N
                )
                    ? new Color32(255, 255, 255, 255)
                    : new Color32(255, 255, 255, 0);
            }
        }

        tex.SetPixels32(px);
        tex.Apply();

        s = Sprite.Create(
            tex,
            new Rect(0, 0, N, N),
            new Vector2(0.5f, 0.5f),
            100f
        );

        spriteCache[type] = s;

        return s;
    }

    static bool Inside(Shape type, float u, float v)
    {
        switch (type)
        {
            case Shape.Circle:
                return (u - 0.5f) * (u - 0.5f)
                     + (v - 0.5f) * (v - 0.5f) <= 0.2304f;

            case Shape.Square:
                return u > 0.06f && u < 0.94f
                    && v > 0.06f && v < 0.94f;

            case Shape.Triangle:
                if (v < 0.06f || v > 0.94f)
                    return false;

                return Mathf.Abs(u - 0.5f)
                    <= ((0.94f - v) / 0.88f) * 0.46f;

            case Shape.Diamond:
                return Mathf.Abs(u - 0.5f)
                     + Mathf.Abs(v - 0.5f) <= 0.47f;

            case Shape.Heart:
                float x = (u - 0.5f) * 2.8f;
                float y = (v - 0.45f) * 2.8f;
                float a = x * x + y * y - 1f;

                return a * a * a - x * x * y * y * y <= 0f;
        }

        return false;
    }
}
