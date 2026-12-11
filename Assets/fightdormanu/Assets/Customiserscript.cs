using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Boss customiser canvas. Put this on an EMPTY GameObject and drag your Canvas
/// into the Canvas slot (or leave it empty to have one created).
/// The empty object and the canvas persist between scenes (DontDestroyOnLoad).
/// Layout: black panel, "CHOSEN BOSS" at the top, "NO POWERUPS!" below it,
/// a clickable boss image in the middle with the boss name underneath.
/// </summary>
public class Customiserscript : MonoBehaviour
{
    [Serializable]
    public class Boss
    {
        public string bossName;
        public Sprite bossSprite;
        [Tooltip("Optional. Leave empty to load a scene with the same name as bossName.")]
        public string sceneNameOverride;

        public string SceneName =>
            string.IsNullOrEmpty(sceneNameOverride) ? bossName : sceneNameOverride;
    }

    public static Customiserscript Instance { get; private set; }

    [Header("Bosses (fill in the Inspector)")]
    public List<Boss> bosses = new List<Boss>();
    [Tooltip("-1 = random boss. Otherwise the index in the list to always use.")]
    public int forcedBossIndex = -1;

    [Header("UI references (all optional - created automatically if empty)")]
    [Tooltip("The Canvas to show. Use Screen Space - Overlay. If empty, a child Canvas is used, or one is created.")]
    public Canvas canvas;
    public GameObject panel;
    public TMP_Text chosenBossTitle;     // "CHOSEN BOSS"
    public TMP_Text noPowerupsText;      // "NO POWERUPS!"
    public Image bossImage;              // clickable image in the middle
    public TMP_Text bossNameText;        // text under the image

    [Header("On click")]
    public AudioClip clickSound;
    [Range(0f, 1f)] public float clickVolume = 1f;
    [Tooltip("Object that gets enabled when the image is clicked.")]
    public GameObject objectToEnable;
    public float delayBeforeSceneLoad = 2f;

    [Header("Persistence")]
    [Tooltip("Hide (disable the Canvas component) once the boss scene has loaded.")]
    public bool hideCanvasAfterSceneLoad = true;
    [Tooltip("Entering any of these scenes destroys the canvas.")]
    public List<string> removeCanvasOnScenes = new List<string>();

    private AudioSource audioSource;
    private Boss currentBoss;
    private bool isLoading;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Duplicate from revisiting the original scene: remove it and its canvas.
            if (canvas != null && canvas.transform.root != transform.root)
                Destroy(canvas.transform.root.gameObject);
            Destroy(transform.root.gameObject);
            return;
        }

        Instance = this;
        SetupCanvas();
        DontDestroyOnLoad(transform.root.gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        BuildMissingUI();
        SetupClickable();

        if (objectToEnable != null) objectToEnable.SetActive(false);

        SceneManager.sceneLoaded += OnSceneLoaded;

        ChooseBoss();
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // ---------------------------------------------------------------- UI

    private void SetupCanvas()
    {
        if (canvas == null)
            canvas = GetComponentInChildren<Canvas>(true);

        if (canvas == null)
        {
            var go = new GameObject("Customiser Canvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
        }

        // Put the canvas under this empty object so both persist together.
        if (canvas.transform.root != transform.root)
            canvas.transform.SetParent(transform, false);
    }

    private void BuildMissingUI()
    {
        if (panel == null)
        {
            panel = new GameObject("BlackPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvas.transform, false);
            var rt = (RectTransform)panel.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = Color.black;
            panel.transform.SetAsFirstSibling();
        }

        if (chosenBossTitle == null)
        {
            chosenBossTitle = CreateText("ChosenBossTitle", "CHOSEN BOSS",
                new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(1000f, 120f), 90);
        }
        else if (string.IsNullOrEmpty(chosenBossTitle.text))
        {
            chosenBossTitle.text = "CHOSEN BOSS";
        }

        if (noPowerupsText == null)
        {
            noPowerupsText = CreateText("NoPowerupsText", "NO POWERUPS!",
                new Vector2(0.5f, 1f), new Vector2(0f, -180f), new Vector2(1000f, 90f), 56);
            noPowerupsText.color = new Color(1f, 0.3f, 0.3f);
        }
        else if (string.IsNullOrEmpty(noPowerupsText.text))
        {
            noPowerupsText.text = "NO POWERUPS!";
        }

        if (bossImage == null)
        {
            var go = new GameObject("BossImage", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 40f);
            rt.sizeDelta = new Vector2(380f, 380f);
            bossImage = go.GetComponent<Image>();
            bossImage.preserveAspect = true;
        }

        if (bossNameText == null)
        {
            bossNameText = CreateText("BossNameText", "",
                new Vector2(0.5f, 0.5f), new Vector2(0f, -220f), new Vector2(1000f, 100f), 64);
        }
    }

    private TMP_Text CreateText(string objName, string content, Vector2 anchor,
                                Vector2 position, Vector2 size, float fontSize)
    {
        var go = new GameObject(objName, typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        return tmp;
    }

    private void SetupClickable()
    {
        bossImage.raycastTarget = true;

        var btn = bossImage.GetComponent<Button>();
        if (btn == null) btn = bossImage.gameObject.AddComponent<Button>();
        btn.targetGraphic = bossImage;
        btn.onClick.RemoveListener(OnBossImageClicked);
        btn.onClick.AddListener(OnBossImageClicked);
    }

    private void RefreshUI()
    {
        if (currentBoss == null) return;

        if (bossImage != null) bossImage.sprite = currentBoss.bossSprite;
        if (bossNameText != null) bossNameText.text = currentBoss.bossName;
    }

    // ---------------------------------------------------------------- Bosses

    private void ChooseBoss()
    {
        if (bosses == null || bosses.Count == 0)
        {
            Debug.LogWarning("Customiserscript: boss list is empty.", this);
            currentBoss = null;
            return;
        }

        int index = (forcedBossIndex >= 0 && forcedBossIndex < bosses.Count)
            ? forcedBossIndex
            : UnityEngine.Random.Range(0, bosses.Count);

        currentBoss = bosses[index];
    }

    // ---------------------------------------------------------------- Flow

    private void OnBossImageClicked()
    {
        if (isLoading || currentBoss == null) return;
        StartCoroutine(ClickRoutine());
    }

    private IEnumerator ClickRoutine()
    {
        isLoading = true;

        if (clickSound != null)
            audioSource.PlayOneShot(clickSound, clickVolume);

        if (objectToEnable != null)
            objectToEnable.SetActive(true);

        yield return new WaitForSecondsRealtime(delayBeforeSceneLoad);

        SceneManager.LoadScene(currentBoss.SceneName);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (string s in removeCanvasOnScenes)
        {
            if (!string.IsNullOrEmpty(s) &&
                string.Equals(scene.name, s, StringComparison.OrdinalIgnoreCase))
            {
                RemoveCanvas();
                return;
            }
        }

        if (isLoading && currentBoss != null &&
            string.Equals(scene.name, currentBoss.SceneName, StringComparison.OrdinalIgnoreCase))
        {
            if (objectToEnable != null) objectToEnable.SetActive(false);
            if (hideCanvasAfterSceneLoad) canvas.enabled = false;
            isLoading = false;
        }
    }

    /// <summary>Shows the canvas again with a freshly chosen boss.</summary>
    public void Show()
    {
        ChooseBoss();
        RefreshUI();
        isLoading = false;
        canvas.enabled = true;
    }

    public void RemoveCanvas()
    {
        Destroy(transform.root.gameObject);
    }
}
