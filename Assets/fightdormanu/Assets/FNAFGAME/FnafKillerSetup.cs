using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FnafKillerSetup : MonoBehaviour
{
    private enum MonsterState
    {
        Cam1,
        Cam2,
        Cam3,
        Cam4,
        Cam5,
        Cam6,
        LeftDoor,
        RightDoor
    }

    [Header("UI Sprites")]
    public Font uiFont;
    public Sprite cameraButtonSprite;
    public Sprite cameraTabSprite;
    public Sprite[] roomSprites = new Sprite[6];
    public Sprite[] monsterSprites = new Sprite[6];
    public Sprite[] staticFrames = new Sprite[0];

    [Header("Static Settings")]
    public Color staticTint = new Color(1f, 1f, 1f, 0.55f);
    public float staticFramesPerSecond = 12f;

    [Header("Sounds")]
    public AudioClip bgClip;
    public AudioClip nearbyOnCamerasClip;
    public AudioClip jumpscareClip;
    public AudioClip heheClip;
    public float nearbyPlayDuration = 1.5f;
    [Range(0f, 100f)] public float heheChancePercent = 25f;

    [Header("Monster Objects")]
    public GameObject jumpscareObject;
    public GameObject leftMonsterLightObject;
    public GameObject rightMonsterLightObject;

    [Header("Monster Camera UI (optional)")]
    [Tooltip("Leave empty to auto-create. Assign your monsterbgimageobject1-6 images here to control them.")]
    public GameObject[] monsterBgImageObjects = new GameObject[6];

    [Header("Jumpscare")]
    public Vector3 jumpscareDropOffset = new Vector3(0f, -800f, 0f);
    public float jumpscareRiseTime = 0.35f;
    public float jumpscareDuration = 1.5f;
    public string loseSceneName = "Lose";

    [Header("AI Timing (seconds)")]
    public Vector2 moveTimeRange = new Vector2(10f, 23f);
    public Vector2 fastMoveTimeRange = new Vector2(4f, 6f);
    [Range(0f, 100f)] public float fastMoveChancePercent = 35f;
    public float doorWaitDuration = 5f;

    [Header("Door Behavior")]
    [Range(0f, 100f)] public float leaveChanceDoorClosedPercent = 45f;
    [Range(0f, 100f)] public float stayChanceDoorOpenPercent = 90f;
    public float doorDecisionInterval = 2f;
    [Range(0f, 100f)] public float lowPowerThresholdPercent = 20f;
    public float lowPowerDoorStayMultiplier = 1.5f;

    [Header("Door Triggers (optional, OfficeManager auto-detected)")]
    public GameObject leftOfficeLightObject;
    public GameObject rightOfficeLightObject;

    private Canvas canvas;
    private Font font;
    private GameObject monitorObject;
    private Image roomImage;
    private Image staticImage;
    private Image[] monsterImages = new Image[6];
    private Button[] tabButtons = new Button[6];
    private Image[] tabImages = new Image[6];
    private Text cameraButtonText;

    private readonly Vector2 referenceResolution = new Vector2(1920f, 1080f);
    private const float monsterSizeFactor = 0.2f;

    private AudioSource bgSource;
    private AudioSource sfxSource;
    private AudioSource nearbySource;
    private Coroutine nearbyStopRoutine;

    private OfficeManager office;
    private readonly Dictionary<string, FieldInfo> officeFields = new Dictionary<string, FieldInfo>();

    private MonsterState state = MonsterState.Cam1;
    private bool monitorOpen;
    private bool gameOver;
    private bool doorLeft;
    private int doorReturnCamera = 4;
    private int selectedCamera = 1;
    private float staticTimer;
    private int staticFrame;
    private float lastNearbySound = -100f;

    private void Awake()
    {
        CacheOffice();
        SetupAudio();
        BuildUI();

        if (jumpscareObject != null)
            jumpscareObject.SetActive(false);

        if (leftMonsterLightObject != null)
            leftMonsterLightObject.SetActive(false);

        if (rightMonsterLightObject != null)
            rightMonsterLightObject.SetActive(false);
    }

    private void Start()
    {
        if (bgSource != null && bgClip != null)
        {
            bgSource.clip = bgClip;
            bgSource.loop = true;
            bgSource.Play();
        }

        SelectCamera(1);
        StartCoroutine(MonsterRoutine());
    }

    private void Update()
    {
        UpdateStatic();
        UpdateMonsterVisuals();
        UpdateNearbySound();
    }

    private void CacheOffice()
    {
        office = FindObjectOfType<OfficeManager>();
        if (office == null)
            return;

        BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        string[] names = { "leftDoorClosed", "rightDoorClosed", "leftLightOn", "rightLightOn" };

        foreach (string name in names)
        {
            FieldInfo field = typeof(OfficeManager).GetField(name, flags);
            if (field != null)
                officeFields[name] = field;
        }
    }

    private bool ReadOfficeBool(string name)
    {
        if (office != null)
        {
            switch (name)
            {
                case "leftDoorClosed": return office.LeftDoorClosed;
                case "rightDoorClosed": return office.RightDoorClosed;
                case "leftLightOn": return office.LeftLightOn;
                case "rightLightOn": return office.RightLightOn;
            }
        }

        FieldInfo field;
        if (officeFields.TryGetValue(name, out field) && field != null)
            return (bool)field.GetValue(office);

        return false;
    }

    private bool OfficeLeftLightOn()
    {
        if (leftOfficeLightObject != null)
            return leftOfficeLightObject.activeSelf;

        if (office != null)
            return office.PhysicalLeftLightOn;

        return ReadOfficeBool("leftLightOn");
    }

    private bool OfficeRightLightOn()
    {
        if (rightOfficeLightObject != null)
            return rightOfficeLightObject.activeSelf;

        if (office != null)
            return office.PhysicalRightLightOn;

        return ReadOfficeBool("rightLightOn");
    }

    private void SetupAudio()
    {
        bgSource = gameObject.AddComponent<AudioSource>();
        bgSource.playOnAwake = false;
        bgSource.loop = true;
        bgSource.spatialBlend = 0f;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;

        nearbySource = gameObject.AddComponent<AudioSource>();
        nearbySource.playOnAwake = false;
        nearbySource.loop = false;
        nearbySource.spatialBlend = 0f;
    }

    private void BuildUI()
    {
        font = ResolveFont();

        GameObject canvasObject = new GameObject("FnafKillerCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;

        monitorObject = CreateImage("CameraMonitor", canvas.transform, null, Color.black, true).gameObject;
        Stretch(monitorObject.GetComponent<RectTransform>());
        monitorObject.SetActive(false);

        roomImage = CreateImage("RoomImage", monitorObject.transform, null, new Color(0.05f, 0.05f, 0.05f, 1f), false);
        Stretch(roomImage.rectTransform);

        for (int i = 0; i < 6; i++)
        {
            string objectName = "monsterbgimageobject" + (i + 1);
            Sprite sprite = (monsterSprites != null && i < monsterSprites.Length) ? monsterSprites[i] : null;

            Image image = null;

            if (monsterBgImageObjects != null && i < monsterBgImageObjects.Length && monsterBgImageObjects[i] != null)
                image = monsterBgImageObjects[i].GetComponent<Image>();

            if (image == null)
            {
                image = FindSceneImage(objectName);
            }

            if (image == null)
            {
                image = CreateImage(objectName, monitorObject.transform, sprite, Color.white, false);
            }
            else
            {
                if (image.transform.parent != monitorObject.transform)
                    image.transform.SetParent(monitorObject.transform, false);

                if (image.sprite == null && sprite != null)
                    image.sprite = sprite;
            }

            image.rectTransform.localScale = Vector3.one;
            ConfigureMonsterRect(image.rectTransform);
            image.raycastTarget = false;
            image.gameObject.SetActive(false);
            monsterImages[i] = image;
        }

        staticImage = CreateImage("Static", monitorObject.transform, null, staticTint, false);
        Stretch(staticImage.rectTransform);
        staticImage.gameObject.SetActive(false);

        for (int i = 0; i < 6; i++)
        {
            int cameraIndex = i + 1;
            Button button = CreateButton("CamButton" + cameraIndex, monitorObject.transform, cameraTabSprite, Color.white, "CAM " + cameraIndex);
            RectTransform rect = button.GetComponent<RectTransform>();
            float step = 1f / 6f;
            rect.anchorMin = new Vector2(i * step, 0.9f);
            rect.anchorMax = new Vector2((i + 1) * step, 1f);
            rect.offsetMin = new Vector2(3f, 3f);
            rect.offsetMax = new Vector2(-3f, -3f);

            button.onClick.AddListener(() => SelectCamera(cameraIndex));
            tabButtons[i] = button;
            tabImages[i] = button.GetComponent<Image>();
        }

        Button cameraButton = CreateButton("CameraButton", canvas.transform, cameraButtonSprite, Color.white, "CAMS");
        RectTransform cameraRect = cameraButton.GetComponent<RectTransform>();
        cameraRect.anchorMin = new Vector2(0.5f, 0f);
        cameraRect.anchorMax = new Vector2(0.5f, 0f);
        cameraRect.pivot = new Vector2(0.5f, 0f);
        cameraRect.anchoredPosition = new Vector2(0f, 40f);
        cameraRect.sizeDelta = new Vector2(340f, 100f);

        cameraButtonText = cameraButton.GetComponentInChildren<Text>();
        cameraButton.onClick.AddListener(ToggleMonitor);
    }

    private Font ResolveFont()
    {
        if (uiFont != null)
            return uiFont;

        Font found = null;

        try { found = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (found == null)
        {
            try { found = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        }

        return found;
    }

    private Image CreateImage(string name, Transform parent, Sprite sprite, Color color, bool raycast)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = raycast;

        return image;
    }

    private Button CreateButton(string name, Transform parent, Sprite sprite, Color color, string label)
    {
        Image image = CreateImage(name, parent, sprite, color, true);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        GameObject textObject = new GameObject(name + "Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(image.transform, false);

        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.font = font;
        text.fontSize = 30;
        text.color = Color.black;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;

        Stretch(text.rectTransform);

        return button;
    }

    private static Image FindSceneImage(string name)
    {
        Image[] images = Resources.FindObjectsOfTypeAll<Image>();

        foreach (Image image in images)
        {
            if (image == null)
                continue;

            GameObject go = image.gameObject;
            if (!go.scene.IsValid())
                continue;

            if (go.name == name)
                return image;
        }

        return null;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void ConfigureMonsterRect(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = referenceResolution * monsterSizeFactor;
        rect.anchoredPosition = Vector2.zero;
    }

    private void RandomizeMonsterX(RectTransform rect)
    {
        float halfWidth = rect.sizeDelta.x * 0.5f;
        float limit = Mathf.Max(0f, referenceResolution.x * 0.5f - halfWidth);
        rect.anchoredPosition = new Vector2(Random.Range(-limit, limit), 0f);
    }

    private void ToggleMonitor()
    {
        monitorOpen = !monitorOpen;
        monitorObject.SetActive(monitorOpen);

        if (office != null)
            office.CamerasOpen = monitorOpen;

        if (cameraButtonText != null)
            cameraButtonText.text = monitorOpen ? "CLOSE" : "CAMS";

        if (monitorOpen)
            RefreshCameraView();
    }

    private void SelectCamera(int cameraIndex)
    {
        selectedCamera = Mathf.Clamp(cameraIndex, 1, 6);
        RefreshCameraView();

        if (CameraIndex(state) == selectedCamera)
            PlayNearbySound(true);
    }

    private void RefreshCameraView()
    {
        if (roomImage != null)
        {
            Sprite sprite = null;
            if (roomSprites != null && selectedCamera - 1 < roomSprites.Length)
                sprite = roomSprites[selectedCamera - 1];

            roomImage.sprite = sprite;
            roomImage.color = sprite != null ? Color.white : new Color(0.05f, 0.05f, 0.05f, 1f);
        }

        for (int i = 0; i < tabImages.Length; i++)
        {
            if (tabImages[i] == null)
                continue;

            bool selected = i + 1 == selectedCamera;
            tabImages[i].color = selected ? Color.white : new Color(0.55f, 0.55f, 0.55f, 1f);
        }

        UpdateMonsterVisuals();
    }

    private void UpdateStatic()
    {
        if (!monitorOpen || staticImage == null)
            return;

        if (staticFrames == null || staticFrames.Length == 0)
        {
            if (staticImage.gameObject.activeSelf)
                staticImage.gameObject.SetActive(false);

            return;
        }

        if (!staticImage.gameObject.activeSelf)
            staticImage.gameObject.SetActive(true);

        staticImage.color = staticTint;

        staticTimer += Time.deltaTime;
        float frameTime = 1f / Mathf.Max(1f, staticFramesPerSecond);

        while (staticTimer >= frameTime)
        {
            staticTimer -= frameTime;
            staticFrame = (staticFrame + 1) % staticFrames.Length;
        }

        staticImage.sprite = staticFrames[staticFrame];
    }

    private void UpdateMonsterVisuals()
    {
        int camera = CameraIndex(state);

        for (int i = 0; i < monsterImages.Length; i++)
        {
            Image image = monsterImages[i];
            if (image == null)
                continue;

            bool show = monitorOpen && camera == i + 1 && selectedCamera == i + 1 && image.sprite != null;

            if (image.gameObject.activeSelf != show)
            {
                if (show)
                    RandomizeMonsterX(image.rectTransform);

                image.gameObject.SetActive(show);
            }
        }

        bool showLeft = state == MonsterState.LeftDoor && OfficeLeftLightOn();
        bool showRight = state == MonsterState.RightDoor && OfficeRightLightOn();

        GameObject leftVisual = leftMonsterLightObject;
        GameObject rightVisual = rightMonsterLightObject;

        if (leftVisual != null && rightVisual != null &&
            leftVisual.transform.position.x > rightVisual.transform.position.x)
        {
            GameObject temp = leftVisual;
            leftVisual = rightVisual;
            rightVisual = temp;
        }

        if (leftVisual != null && leftVisual.activeSelf != showLeft)
            leftVisual.SetActive(showLeft);

        if (rightVisual != null && rightVisual.activeSelf != showRight)
            rightVisual.SetActive(showRight);
    }

    private void UpdateNearbySound()
    {
        if (!monitorOpen || nearbyOnCamerasClip == null || nearbySource == null)
            return;

        if (CameraIndex(state) != selectedCamera)
            return;

        if (Time.time - lastNearbySound >= 2.5f)
            PlayNearbySound(true);
    }

    private void PlayNearbySound(bool force)
    {
        if (nearbyOnCamerasClip == null || nearbySource == null)
            return;

        if (!force && Time.time - lastNearbySound < 2.5f)
            return;

        float clipLength = nearbyOnCamerasClip.length;
        float duration = Mathf.Min(nearbyPlayDuration, clipLength);
        float startTime = clipLength > duration ? Random.Range(0f, clipLength - duration) : 0f;

        if (nearbyStopRoutine != null)
            StopCoroutine(nearbyStopRoutine);

        nearbySource.Stop();
        nearbySource.clip = nearbyOnCamerasClip;
        nearbySource.time = startTime;
        nearbySource.Play();

        lastNearbySound = Time.time;
        nearbyStopRoutine = StartCoroutine(StopNearbyAfter(duration));
    }

    private IEnumerator StopNearbyAfter(float duration)
    {
        yield return new WaitForSeconds(duration);

        if (nearbySource != null)
            nearbySource.Stop();

        nearbyStopRoutine = null;
    }

    private void PlayHehe()
    {
        if (heheClip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(heheClip);
    }

    private void PlayHeheMaybe()
    {
        if (Random.Range(0f, 100f) <= heheChancePercent)
            PlayHehe();
    }

    private IEnumerator MonsterRoutine()
    {
        int camera = 1;
        state = StateForCamera(camera);

        while (!gameOver)
        {
            bool fastMove = Random.Range(0f, 100f) < fastMoveChancePercent;

            float wait = fastMove
                ? Random.Range(fastMoveTimeRange.x, fastMoveTimeRange.y)
                : Random.Range(moveTimeRange.x, moveTimeRange.y);

            yield return new WaitForSeconds(Mathf.Max(0.5f, wait));

            if (gameOver)
                yield break;

            if (camera >= 5)
            {
                int side = camera == 5 ? -1 : 1;
                state = side < 0 ? MonsterState.LeftDoor : MonsterState.RightDoor;
                PlayHehe();

                yield return StartCoroutine(DoorRoutine(side));

                if (gameOver)
                    yield break;

                if (doorLeft)
                {
                    camera = Mathf.Clamp(doorReturnCamera, 1, 4);
                    state = StateForCamera(camera);
                    continue;
                }

                yield break;
            }

            if (camera == 4)
            {
                camera = Random.value < 0.5f ? 5 : 6;
                state = StateForCamera(camera);
                PlayHeheMaybe();
                continue;
            }

            int advance = fastMove ? 2 : 1;
            camera = Mathf.Min(4, camera + advance);
            state = StateForCamera(camera);
            PlayHeheMaybe();
        }
    }

    private IEnumerator DoorRoutine(int side)
    {
        bool leftSide = side < 0;
        float timer = Mathf.Max(0.1f, doorWaitDuration);
        float decisionTimer = 0f;
        float interval = Mathf.Max(0.1f, doorDecisionInterval);

        doorLeft = false;
        doorReturnCamera = 4;

        while (!gameOver)
        {
            bool doorClosed = leftSide
                ? ReadOfficeBool("leftDoorClosed")
                : ReadOfficeBool("rightDoorClosed");

            decisionTimer += Time.deltaTime;

            if (decisionTimer >= interval)
            {
                decisionTimer = 0f;

                bool lowPower = office != null && office.Power <= lowPowerThresholdPercent;

                bool leave;

                if (doorClosed)
                {
                    float chance = leaveChanceDoorClosedPercent;

                    if (lowPower && lowPowerDoorStayMultiplier > 1f)
                        chance /= lowPowerDoorStayMultiplier;

                    leave = Random.Range(0f, 100f) < chance;
                }
                else
                {
                    leave = Random.Range(0f, 100f) > stayChanceDoorOpenPercent;
                }

                if (leave)
                {
                    doorLeft = true;
                    doorReturnCamera = RandomReturnCamera();
                    yield break;
                }
            }

            if (doorClosed)
            {
                timer = Mathf.Max(0.1f, doorWaitDuration);
            }
            else
            {
                timer -= Time.deltaTime;

                if (timer <= 0f)
                {
                    TriggerJumpscare();
                    yield break;
                }
            }

            yield return null;
        }
    }

    private int RandomReturnCamera()
    {
        float roll = Random.Range(0f, 100f);

        if (roll < 60f) return 4;
        if (roll < 85f) return 3;
        if (roll < 95f) return 2;
        return 1;
    }

    private static int CameraIndex(MonsterState current)
    {
        switch (current)
        {
            case MonsterState.Cam1: return 1;
            case MonsterState.Cam2: return 2;
            case MonsterState.Cam3: return 3;
            case MonsterState.Cam4: return 4;
            case MonsterState.Cam5: return 5;
            case MonsterState.Cam6: return 6;
            default: return 0;
        }
    }

    private static MonsterState StateForCamera(int camera)
    {
        switch (camera)
        {
            case 2: return MonsterState.Cam2;
            case 3: return MonsterState.Cam3;
            case 4: return MonsterState.Cam4;
            case 5: return MonsterState.Cam5;
            case 6: return MonsterState.Cam6;
            default: return MonsterState.Cam1;
        }
    }

    public void TriggerJumpscare()
    {
        if (gameOver)
            return;

        gameOver = true;

        if (monitorOpen)
        {
            monitorOpen = false;
            monitorObject.SetActive(false);

            if (office != null)
                office.CamerasOpen = false;

            if (cameraButtonText != null)
                cameraButtonText.text = "CAMS";
        }

        if (leftMonsterLightObject != null)
            leftMonsterLightObject.SetActive(false);

        if (rightMonsterLightObject != null)
            rightMonsterLightObject.SetActive(false);

        StartCoroutine(JumpscareRoutine());
    }

    private IEnumerator JumpscareRoutine()
    {
        float startTime = Time.time;
        float clipLength = jumpscareClip != null ? jumpscareClip.length : 0f;
        float holdTime = Mathf.Max(jumpscareDuration, clipLength);

        if (jumpscareClip != null && sfxSource != null)
        {
            sfxSource.Stop();
            sfxSource.clip = jumpscareClip;
            sfxSource.loop = true;
            sfxSource.Play();
        }

        if (jumpscareObject != null)
        {
            jumpscareObject.SetActive(true);

            Vector3 face = GetJumpscareFacePosition();
            Vector3 start = GetJumpscareOffscreenPosition(face);
            SetJumpscarePosition(start);

            float rise = Mathf.Max(0.01f, jumpscareRiseTime);
            float t = 0f;

            while (t < rise)
            {
                t += Time.deltaTime;
                float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / rise));
                SetJumpscarePosition(Vector3.Lerp(start, face, progress));
                yield return null;
            }

            SetJumpscarePosition(face);

            while (Time.time - startTime < holdTime)
                yield return null;

            SetJumpscarePosition(face);
        }
        else
        {
            while (Time.time - startTime < holdTime)
                yield return null;
        }

        if (sfxSource != null)
        {
            sfxSource.loop = false;
            sfxSource.Stop();
        }

        SceneManager.LoadScene(loseSceneName);
    }

    private Vector3 GetJumpscarePosition()
    {
        RectTransform rect = jumpscareObject.transform as RectTransform;
        if (rect != null)
            return rect.anchoredPosition;

        return jumpscareObject.transform.localPosition;
    }

    private Vector3 GetJumpscareFacePosition()
    {
        Vector3 home = GetJumpscarePosition();
        Camera cam = Camera.main;

        if (cam == null)
            return home;

        home.x = cam.transform.position.x;
        home.y = cam.transform.position.y;
        return home;
    }

    private Vector3 GetJumpscareOffscreenPosition(Vector3 face)
    {
        Camera cam = Camera.main;

        if (cam == null)
            return face + jumpscareDropOffset;

        float halfHeight;

        if (cam.orthographic)
        {
            halfHeight = cam.orthographicSize;
        }
        else
        {
            float distance = Mathf.Abs(face.z - cam.transform.position.z);
            halfHeight = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * distance;
        }

        float spriteHalfHeight = 0f;
        SpriteRenderer renderer = jumpscareObject.GetComponentInChildren<SpriteRenderer>();

        if (renderer != null)
            spriteHalfHeight = renderer.bounds.extents.y;

        Vector3 start = face;
        start.y = cam.transform.position.y - halfHeight - spriteHalfHeight;
        return start;
    }

    private void SetJumpscarePosition(Vector3 position)
    {
        RectTransform rect = jumpscareObject.transform as RectTransform;
        if (rect != null)
        {
            rect.anchoredPosition = position;
            return;
        }

        jumpscareObject.transform.localPosition = position;
    }
}
