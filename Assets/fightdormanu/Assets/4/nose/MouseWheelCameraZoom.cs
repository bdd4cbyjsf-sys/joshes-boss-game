using UnityEngine;
using UnityEngine.UI;

public class MouseWheelCameraZoom : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float minSize = 7f;
    [SerializeField] private float maxSize = 20f;
    [SerializeField] private float zoomSpeed = 2f;

    private void Awake()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera == null) targetCamera = GetComponent<Camera>();
        ApplySize(targetCamera != null ? targetCamera.orthographicSize : minSize);
        CreateZoomHint();
    }

    private void Update()
    {
        if (targetCamera == null) return;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) <= 0.001f) return;

        ApplySize(targetCamera.orthographicSize - scroll * zoomSpeed);
    }

    private void ApplySize(float size)
    {
        if (targetCamera == null) return;
        targetCamera.orthographic = true;
        targetCamera.orthographicSize = Mathf.Clamp(size, minSize, maxSize);
    }

    private void CreateZoomHint()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("ZoomHintCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        GameObject textGO = new GameObject("ZoomHintText");
        textGO.transform.SetParent(canvas.transform, false);

        Text text = textGO.AddComponent<Text>();
        text.text = "USE THE MOUSE WHEEL TO ZOOM IN AND OUT";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 20;
        text.color = Color.white;
        text.alignment = TextAnchor.LowerCenter;
        text.raycastTarget = false;

        RectTransform rect = textGO.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, 10f);
        rect.sizeDelta = new Vector2(700f, 40f);
    }
}
