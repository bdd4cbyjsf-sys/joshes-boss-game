using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class RandomButtonActivator : MonoBehaviour
{
    [Header("Button Settings")]
    public Button targetButton;
    public int maxClicks = 5;

    [Header("Time Settings (seconds)")]
    public float minDelay = 10f;
    public float maxDelay = 30f;

    [Header("Scene Settings")]
    public string nextSceneName;

    [Header("Boss Health Bar Colors")]
    public Color bossBarRed = new Color(0.6f, 0.05f, 0.05f, 1f);
    public Color bossTextRed = new Color(1f, 0.2f, 0.2f, 1f);
    public Color bossBarLightRed = new Color(1f, 0.55f, 0.55f, 1f);
    public Color bossBarTextBlack = Color.black;

    private int currentClickCount = 0;
    private bool isWaiting = false;

    private RectTransform canvasRectTransform;
    private RectTransform buttonRectTransform;

    private Image bossBarFill;
    private Text bossClickText;
    private RectTransform bossBarRoot;
    private Coroutine fillCoroutine;

    void Start()
    {
        ApplyCanvasReferenceResolution();

        if (targetButton == null)
        {
            Debug.LogError("No button assigned to RandomButtonActivator.");
            return;
        }

        // Cache Canvas and set sorting order
        Canvas canvas = targetButton.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Button is not inside a Canvas.");
            return;
        }

        // *** ADDED: Set Canvas Sorting Order to 123 ***
        canvas.sortingOrder = 123;

        canvasRectTransform = canvas.GetComponent<RectTransform>();
        buttonRectTransform = targetButton.GetComponent<RectTransform>();

        targetButton.gameObject.SetActive(false);
        targetButton.onClick.AddListener(OnButtonClick);

        DisableButtonNavigation();

        CreateBossHealthBar();

        StartCoroutine(EnableButtonAfterRandomDelay());
    }

    void Update()
    {
        // Keep controller/remote focus on the target button when it appears (for Fire TV navigation).
        if (targetButton != null && targetButton.gameObject.activeInHierarchy && EventSystem.current != null)
        {
            if (EventSystem.current.currentSelectedGameObject == null)
                EventSystem.current.SetSelectedGameObject(targetButton.gameObject);
        }
    }

    void OnButtonClick()
    {
        currentClickCount++;
        UpdateBossHealthBar();
        targetButton.gameObject.SetActive(false);

        if (currentClickCount >= maxClicks)
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            StartCoroutine(EnableButtonAfterRandomDelay());
        }
    }

    System.Collections.IEnumerator EnableButtonAfterRandomDelay()
    {
        if (isWaiting) yield break;
        isWaiting = true;

        float delay = Random.Range(minDelay, maxDelay);
        yield return new WaitForSeconds(delay);

        SetButtonToRandomPosition();
        targetButton.gameObject.SetActive(true);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(targetButton.gameObject);

        isWaiting = false;
    }

    private void SetButtonToRandomPosition()
    {
        Vector2 canvasSize = canvasRectTransform.rect.size;
        Vector2 buttonSize = buttonRectTransform.rect.size;

        float x = Random.Range(-canvasSize.x / 2 + buttonSize.x / 2, canvasSize.x / 2 - buttonSize.x / 2);
        float y = Random.Range(-canvasSize.y / 2 + buttonSize.y / 2, canvasSize.y / 2 - buttonSize.y / 2);

        buttonRectTransform.anchoredPosition = new Vector2(x, y);
    }

    private void ApplyCanvasReferenceResolution()
    {
        Canvas[] canvases = Resources.FindObjectsOfTypeAll<Canvas>();
        foreach (Canvas canvas in canvases)
        {
            if (canvas == null) continue;
            if (!canvas.gameObject.scene.IsValid()) continue;

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null)
                scaler = canvas.gameObject.AddComponent<CanvasScaler>();

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1366f, 768f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }
    }

    private void CreateBossHealthBar()
    {
        if (canvasRectTransform == null) return;

        Font font = GetUIFont();
        Sprite whiteSprite = CreateWhiteSprite();

        GameObject rootGO = new GameObject("BossHealthBar", typeof(RectTransform), typeof(Image));
        rootGO.transform.SetParent(canvasRectTransform, false);
        rootGO.transform.SetAsFirstSibling();

        RectTransform root = rootGO.GetComponent<RectTransform>();
        bossBarRoot = root;
        root.anchorMin = new Vector2(1f, 1f);
        root.anchorMax = new Vector2(1f, 1f);
        root.pivot = new Vector2(1f, 1f);
        root.anchoredPosition = new Vector2(-10f, -10f);
        root.sizeDelta = new Vector2(255f, 38.25f);

        Image rootImage = rootGO.GetComponent<Image>();
        rootImage.sprite = whiteSprite;
        rootImage.color = bossBarRed;
        rootImage.raycastTarget = false;

        GameObject labelGO = new GameObject("BossLabel", typeof(RectTransform), typeof(Text));
        labelGO.transform.SetParent(root, false);
        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0f, 0f);
        labelRect.anchorMax = new Vector2(0f, 1f);
        labelRect.pivot = new Vector2(0f, 0.5f);
        labelRect.anchoredPosition = new Vector2(6.375f, 0f);
        labelRect.sizeDelta = new Vector2(68f, -8.5f);

        Text labelText = labelGO.GetComponent<Text>();
        labelText.text = "BOSS";
        labelText.font = font;
        labelText.fontSize = 20;
        labelText.fontStyle = FontStyle.Bold;
        labelText.color = bossTextRed;
        labelText.alignment = TextAnchor.MiddleCenter;
        labelText.raycastTarget = false;

        Outline labelOutline = labelGO.AddComponent<Outline>();
        labelOutline.effectColor = Color.black;
        labelOutline.effectDistance = new Vector2(0.85f, -0.85f);

        GameObject barGO = new GameObject("BossBar", typeof(RectTransform), typeof(Image));
        barGO.transform.SetParent(root, false);
        RectTransform barRect = barGO.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0f, 0f);
        barRect.anchorMax = new Vector2(1f, 1f);
        barRect.offsetMin = new Vector2(80.75f, 6.375f);
        barRect.offsetMax = new Vector2(-6.375f, -6.375f);

        bossBarFill = barGO.GetComponent<Image>();
        bossBarFill.sprite = whiteSprite;
        bossBarFill.color = bossBarLightRed;
        bossBarFill.raycastTarget = false;
        bossBarFill.type = Image.Type.Filled;
        bossBarFill.fillMethod = Image.FillMethod.Horizontal;
        bossBarFill.fillOrigin = (int)Image.OriginHorizontal.Right;
        bossBarFill.fillAmount = 1f;

        GameObject clickGO = new GameObject("BossClickText", typeof(RectTransform), typeof(Text));
        clickGO.transform.SetParent(barGO.transform, false);
        RectTransform clickRect = clickGO.GetComponent<RectTransform>();
        clickRect.anchorMin = Vector2.zero;
        clickRect.anchorMax = Vector2.one;
        clickRect.offsetMin = Vector2.zero;
        clickRect.offsetMax = Vector2.zero;

        bossClickText = clickGO.GetComponent<Text>();
        bossClickText.font = font;
        bossClickText.fontSize = 17;
        bossClickText.fontStyle = FontStyle.Bold;
        bossClickText.color = bossBarTextBlack;
        bossClickText.alignment = TextAnchor.MiddleCenter;
        bossClickText.raycastTarget = false;

        UpdateBossHealthBar();
    }

    private void UpdateBossHealthBar()
    {
        if (bossClickText != null)
            bossClickText.text = Mathf.Max(0, maxClicks - currentClickCount).ToString();

        if (bossBarFill != null)
        {
            float remaining = 1f - (float)currentClickCount / Mathf.Max(1, maxClicks);
            float target = Mathf.Clamp01(remaining);

            if (fillCoroutine != null)
                StopCoroutine(fillCoroutine);

            fillCoroutine = StartCoroutine(AnimateBossBar(target));
        }
    }

    private System.Collections.IEnumerator AnimateBossBar(float target)
    {
        float start = bossBarFill.fillAmount;

        if (Mathf.Approximately(start, target))
        {
            bossBarFill.fillAmount = target;
            fillCoroutine = null;
            yield break;
        }

        float duration = 0.35f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float eased = 1f - Mathf.Pow(1f - p, 3f);

            bossBarFill.fillAmount = Mathf.Lerp(start, target, eased);
            bossBarFill.color = Color.Lerp(Color.white, bossBarLightRed, eased);

            if (bossBarRoot != null)
            {
                float pop = 1f + 0.06f * Mathf.Sin(p * Mathf.PI);
                bossBarRoot.localScale = new Vector3(pop, pop, 1f);
            }

            yield return null;
        }

        bossBarFill.fillAmount = target;
        bossBarFill.color = bossBarLightRed;

        if (bossBarRoot != null)
            bossBarRoot.localScale = Vector3.one;

        fillCoroutine = null;
    }

    private Sprite CreateWhiteSprite()
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 100f);
    }

    private Font GetUIFont()
    {
        Font font = null;
        try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (font == null)
        {
            try { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        }
        if (font == null)
            font = Font.CreateDynamicFontFromOSFont("Arial", 16);
        return font;
    }

    private void DisableButtonNavigation()
    {
        // Keep navigation enabled for Fire TV remote / controller UI focus.
        if (targetButton != null)
        {
            Navigation nav = targetButton.navigation;
            nav.mode = Navigation.Mode.Automatic;
            targetButton.navigation = nav;
        }
    }
}

