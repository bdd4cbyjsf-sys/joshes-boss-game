using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    private static MobileJoystick instance;

    public static float Horizontal { get; private set; }
    public static float Vertical { get; private set; }
    public static bool Enabled { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;
        GameObject go = new GameObject("MobileJoystickUI");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<MobileJoystick>();
        instance.BuildUI();
    }

    private Canvas canvas;
    private RectTransform joystickRoot;
    private RectTransform knob;
    private RectTransform baseRect;
    private Image knobImage;
    private Image baseImage;
    private Text toggleLabel;
    private float radius = 70f;
    private int pointerId = -999;
    private Vector2 pointerStart;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void BuildUI()
    {
        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120; // below fight button canvas adjustments but above gameplay; small footprint
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1366f, 768f);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        Font font = GetFont();
        Sprite sprite = CreateSprite();

        // Toggle button (small "JS")
        GameObject toggleGO = new GameObject("JSToggle", typeof(RectTransform), typeof(Image), typeof(Button));
        toggleGO.transform.SetParent(transform, false);
        RectTransform toggleRect = toggleGO.GetComponent<RectTransform>();
        toggleRect.anchorMin = new Vector2(0f, 0f);
        toggleRect.anchorMax = new Vector2(0f, 0f);
        toggleRect.pivot = new Vector2(0f, 0f);
        toggleRect.anchoredPosition = new Vector2(18f, 18f);
        toggleRect.sizeDelta = new Vector2(52f, 52f);
        Image toggleImg = toggleGO.GetComponent<Image>();
        toggleImg.sprite = sprite;
        toggleImg.color = new Color(0f, 0f, 0f, 0.55f);
        Button toggleBtn = toggleGO.GetComponent<Button>();
        toggleBtn.targetGraphic = toggleImg;
        toggleBtn.onClick.AddListener(Toggle);

        GameObject tTextGO = new GameObject("Text", typeof(RectTransform), typeof(Text));
        tTextGO.transform.SetParent(toggleGO.transform, false);
        RectTransform tTextRect = tTextGO.GetComponent<RectTransform>();
        tTextRect.anchorMin = Vector2.zero;
        tTextRect.anchorMax = Vector2.one;
        tTextRect.offsetMin = Vector2.zero;
        tTextRect.offsetMax = Vector2.zero;
        toggleLabel = tTextGO.GetComponent<Text>();
        toggleLabel.font = font;
        toggleLabel.text = "JS";
        toggleLabel.alignment = TextAnchor.MiddleCenter;
        toggleLabel.color = Color.white;
        toggleLabel.fontSize = 22;
        toggleLabel.fontStyle = FontStyle.Bold;
        toggleLabel.raycastTarget = false;

        // Joystick root (hidden by default)
        GameObject rootGO = new GameObject("JoystickRoot", typeof(RectTransform));
        rootGO.transform.SetParent(transform, false);
        joystickRoot = rootGO.GetComponent<RectTransform>();
        joystickRoot.anchorMin = new Vector2(0f, 0f);
        joystickRoot.anchorMax = new Vector2(0f, 0f);
        joystickRoot.pivot = new Vector2(0.5f, 0.5f);
        joystickRoot.anchoredPosition = new Vector2(140f, 150f);
        joystickRoot.sizeDelta = new Vector2(180f, 180f);

        GameObject baseGO = new GameObject("Base", typeof(RectTransform), typeof(Image));
        baseGO.transform.SetParent(joystickRoot, false);
        baseRect = baseGO.GetComponent<RectTransform>();
        baseRect.anchorMin = new Vector2(0.5f, 0.5f);
        baseRect.anchorMax = new Vector2(0.5f, 0.5f);
        baseRect.pivot = new Vector2(0.5f, 0.5f);
        baseRect.anchoredPosition = Vector2.zero;
        baseRect.sizeDelta = new Vector2(160f, 160f);
        baseImage = baseGO.GetComponent<Image>();
        baseImage.sprite = sprite;
        baseImage.color = new Color(1f, 1f, 1f, 0.18f);
        baseImage.raycastTarget = true;

        GameObject knobGO = new GameObject("Knob", typeof(RectTransform), typeof(Image));
        knobGO.transform.SetParent(joystickRoot, false);
        knob = knobGO.GetComponent<RectTransform>();
        knob.anchorMin = new Vector2(0.5f, 0.5f);
        knob.anchorMax = new Vector2(0.5f, 0.5f);
        knob.pivot = new Vector2(0.5f, 0.5f);
        knob.anchoredPosition = Vector2.zero;
        knob.sizeDelta = new Vector2(72f, 72f);
        knobImage = knobGO.GetComponent<Image>();
        knobImage.sprite = sprite;
        knobImage.color = new Color(1f, 1f, 1f, 0.45f);
        knobImage.raycastTarget = false;

        // Invisible drag catcher over base area
        EventTrigger trigger = baseGO.AddComponent<EventTrigger>();
        AddEntry(trigger, EventTriggerType.PointerDown, (data) => OnPointerDown((PointerEventData)data));
        AddEntry(trigger, EventTriggerType.Drag, (data) => OnDrag((PointerEventData)data));
        AddEntry(trigger, EventTriggerType.PointerUp, (data) => OnPointerUp((PointerEventData)data));

        joystickRoot.gameObject.SetActive(false);
        Enabled = false;
        ApplyToggleVisual();
    }

    private void AddEntry(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> cb)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(cb);
        trigger.triggers.Add(entry);
    }

    private void Toggle()
    {
        Enabled = !Enabled;
        if (joystickRoot != null) joystickRoot.gameObject.SetActive(Enabled);
        if (!Enabled) ResetStick();
        ApplyToggleVisual();
    }

    private void ApplyToggleVisual()
    {
        if (toggleLabel == null) return;
        toggleLabel.color = Enabled ? new Color(0.4f, 1f, 0.5f, 1f) : Color.white;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!Enabled) return;
        pointerId = eventData.pointerId;
        pointerStart = eventData.position;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!Enabled) return;
        if (pointerId != eventData.pointerId) return;
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, eventData.position, eventData.pressEventCamera, out local);
        Vector2 clamped = Vector2.ClampMagnitude(local, radius);
        knob.anchoredPosition = clamped;
        Vector2 v = clamped / radius;
        Horizontal = v.x;
        Vertical = v.y;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (pointerId != eventData.pointerId) return;
        ResetStick();
    }

    private void ResetStick()
    {
        pointerId = -999;
        Horizontal = 0f;
        Vertical = 0f;
        if (knob != null) knob.anchoredPosition = Vector2.zero;
    }

    private static Font GetFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    private static Sprite CreateSprite()
    {
        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] cols = new Color[16];
        for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
    }
}
