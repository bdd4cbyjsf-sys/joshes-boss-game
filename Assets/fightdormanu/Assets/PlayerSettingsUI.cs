using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerSettingsUI : MonoBehaviour
{
    [Header("Skins (3 options)")]
    public GameSettingsManager.SkinOption[] skins = new GameSettingsManager.SkinOption[3];

    [Header("Theme")]
    public Color backgroundTop = new Color(0.07f, 0.08f, 0.17f, 1f);
    public Color backgroundBottom = new Color(0.28f, 0.08f, 0.32f, 1f);
    public Color panelColor = new Color(0.11f, 0.12f, 0.22f, 0.97f);
    public Color cardColor = new Color(0.15f, 0.16f, 0.28f, 1f);
    public Color accentColor = new Color(0.35f, 0.76f, 1f, 1f);
    public Color goldColor = new Color(1f, 0.82f, 0.25f, 1f);
    public Color successColor = new Color(0.4f, 1f, 0.55f, 1f);
    public Color dangerColor = new Color(1f, 0.32f, 0.38f, 1f);
    public Color textColor = new Color(0.93f, 0.95f, 1f, 1f);
    public Color mutedTextColor = new Color(0.65f, 0.68f, 0.82f, 1f);

    [Header("Scenes")]
    public string backScene = "BOSSFIGHTER2";
    public string adminScene = "Admin";

    private class SkinCard
    {
        public int index;
        public Image background;
        public Image preview;
        public Text previewHint;
        public Text nameText;
        public Button button;
        public Text buttonLabel;
        public GameObject selectedBadge;
    }

    private GameSettingsManager manager;
    private Canvas canvas;
    private Text coinsText;
    private Text difficultyLabel;
    private Text toastText;
    private Coroutine toastRoutine;
    private ScrollRect skinScroll;
    private readonly List<SkinCard> cards = new List<SkinCard>();

    private GameObject adminPanel;
    private InputField codeInput;
    private Text adminStatus;
    private Text attemptsText;
    private Button adminSubmit;
    private Text adminSubmitLabel;
    private bool adminGranted;

    private void Awake()
    {
        manager = GameSettingsManager.Instance;
        if (manager == null) manager = GetComponent<GameSettingsManager>();
        if (manager == null)
        {
            GameObject go = new GameObject("Game Settings");
            manager = go.AddComponent<GameSettingsManager>();
        }

        EnsureSkinDefaults();
        manager.ConfigureSkins(skins);
        BuildUI();
        RefreshAll();
    }

    private void Update()
    {
        if (adminPanel == null || !adminPanel.activeSelf || adminGranted) return;

        int secondsLeft = 0;
        bool locked = manager != null && manager.IsAdminLocked(out secondsLeft);

        if (locked)
        {
            adminStatus.text = "Locked. Try again in " + GameSettingsManager.FormatTime(secondsLeft) + ".";
            adminStatus.color = dangerColor;
            if (codeInput.interactable) codeInput.interactable = false;
            if (adminSubmit.interactable) adminSubmit.interactable = false;
            adminSubmitLabel.text = "LOCKED";
        }
        else if (!codeInput.interactable)
        {
            RefreshAdminState();
        }

        if (!locked && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
            SubmitCode();
    }

    private void EnsureSkinDefaults()
    {
        if (skins == null || skins.Length < 3)
        {
            GameSettingsManager.SkinOption[] resized = new GameSettingsManager.SkinOption[3];
            if (skins != null)
            {
                for (int i = 0; i < skins.Length && i < resized.Length; i++)
                    resized[i] = skins[i];
            }
            skins = resized;
        }

        for (int i = 0; i < skins.Length; i++)
        {
            if (skins[i] != null) continue;
            skins[i] = new GameSettingsManager.SkinOption();
            skins[i].displayName = i == 0 ? "Default" : "Skin " + (i + 1);
            skins[i].price = i == 0 ? 0 : i * 100;
        }
    }

    private void BuildUI()
    {
        UIRuntime.EnsureEventSystem();
        canvas = UIRuntime.CreateCanvas("PlayerSettingsCanvas", 60);

        Image background = UIRuntime.CreateImage(canvas.transform, "Background", UIRuntime.GradientSprite(backgroundTop, backgroundBottom), Color.white);
        UIRuntime.Stretch(background.rectTransform);

        Image topAccent = UIRuntime.CreateImage(canvas.transform, "TopAccent", UIRuntime.WhiteSprite, accentColor);
        UIRuntime.SetRect(topAccent.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 8f));

        Image glowA = UIRuntime.CreateImage(canvas.transform, "GlowA", UIRuntime.CircleSprite, new Color(accentColor.r, accentColor.g, accentColor.b, 0.1f));
        UIRuntime.SetRect(glowA.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(190f, -170f), new Vector2(640f, 640f));

        Image glowB = UIRuntime.CreateImage(canvas.transform, "GlowB", UIRuntime.CircleSprite, new Color(goldColor.r, goldColor.g, goldColor.b, 0.07f));
        UIRuntime.SetRect(glowB.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-170f, 120f), new Vector2(760f, 760f));

        Text title = UIRuntime.CreateText(canvas.transform, "Title", "PLAYER SETTINGS", 66, textColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(1400f, 84f));
        title.fontStyle = FontStyle.Bold;
        UIRuntime.AddShadow(title, new Color(0f, 0f, 0f, 0.55f), new Vector2(0f, -3f));

        Text subtitle = UIRuntime.CreateText(canvas.transform, "Subtitle", "Customize your fighter, game mode and admin access", 26, mutedTextColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -124f), new Vector2(1400f, 40f));

        Button back = UIRuntime.CreateButton(canvas.transform, "BackButton", "<  BACK", new Color(0.17f, 0.19f, 0.32f, 1f), OnBackClicked);
        UIRuntime.SetRect(back.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -28f), new Vector2(200f, 66f));
        Text backLabel = back.GetComponentInChildren<Text>();
        if (backLabel != null) backLabel.fontSize = 28;

        Image coinPill = UIRuntime.CreateImage(canvas.transform, "CoinPill", UIRuntime.RoundedSprite, new Color(0.08f, 0.09f, 0.18f, 0.96f), Image.Type.Sliced);
        UIRuntime.SetRect(coinPill.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -28f), new Vector2(300f, 66f));
        UIRuntime.AddShadow(coinPill, new Color(0f, 0f, 0f, 0.4f), new Vector2(0f, -3f));

        Text coinIcon = UIRuntime.CreateText(coinPill.transform, "CoinIcon", "$", 38, goldColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(coinIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(42f, 0f), new Vector2(60f, 60f));
        coinIcon.fontStyle = FontStyle.Bold;

        coinsText = UIRuntime.CreateText(coinPill.transform, "CoinCount", "0", 32, goldColor, TextAnchor.MiddleLeft);
        UIRuntime.Stretch(coinsText.rectTransform, 86f, 22f, 0f, 0f);
        coinsText.fontStyle = FontStyle.Bold;

        Text skinsLabel = UIRuntime.CreateText(canvas.transform, "SkinsLabel", "CHOOSE YOUR SKIN", 24, mutedTextColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(skinsLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 352f), new Vector2(800f, 32f));
        skinsLabel.fontStyle = FontStyle.Bold;

        const float cardWidth = 440f;
        const float cardSpacing = 46f;
        const float rowWidth = 1500f;
        const float rowHeight = 520f;
        const float rowCenterY = 55f;

        int cardCount = Mathf.Max(3, manager != null ? manager.SkinCount : 0);

        GameObject scrollGO = new GameObject("SkinsScroll", typeof(RectTransform), typeof(ScrollRect));
        scrollGO.transform.SetParent(canvas.transform, false);
        RectTransform scrollRectTransform = scrollGO.GetComponent<RectTransform>();
        UIRuntime.SetRect(scrollRectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, rowCenterY), new Vector2(rowWidth, rowHeight));

        skinScroll = scrollGO.GetComponent<ScrollRect>();
        skinScroll.horizontal = true;
        skinScroll.vertical = false;
        skinScroll.movementType = ScrollRect.MovementType.Clamped;
        skinScroll.inertia = true;
        skinScroll.scrollSensitivity = 40f;

        GameObject viewportGO = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        viewportGO.transform.SetParent(scrollGO.transform, false);
        RectTransform viewportRect = viewportGO.GetComponent<RectTransform>();
        UIRuntime.Stretch(viewportRect);
        Image viewportImage = viewportGO.GetComponent<Image>();
        viewportImage.color = new Color(0f, 0f, 0f, 0f);
        viewportImage.raycastTarget = true;

        GameObject rowGO = new GameObject("SkinsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        rowGO.transform.SetParent(viewportGO.transform, false);
        RectTransform rowRect = rowGO.GetComponent<RectTransform>();
        float contentWidth = Mathf.Max(rowWidth, cardCount * cardWidth + Mathf.Max(0, cardCount - 1) * cardSpacing);
        UIRuntime.SetRect(rowRect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(contentWidth, rowHeight));

        HorizontalLayoutGroup rowLayout = rowGO.GetComponent<HorizontalLayoutGroup>();
        rowLayout.spacing = cardSpacing;
        rowLayout.childAlignment = TextAnchor.MiddleCenter;
        rowLayout.childControlWidth = true;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = false;
        rowLayout.childForceExpandHeight = false;

        skinScroll.viewport = viewportRect;
        skinScroll.content = rowRect;

        for (int i = 0; i < cardCount; i++)
            CreateSkinCard(rowRect, i);

        if (cardCount > 3)
        {
            float arrowX = rowWidth * 0.5f + 40f;
            Button prevArrow = UIRuntime.CreateButton(canvas.transform, "SkinsPrev", "<", new Color(0.17f, 0.19f, 0.32f, 0.92f), () => ScrollSkins(-1));
            UIRuntime.SetRect(prevArrow.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-arrowX, rowCenterY), new Vector2(72f, 72f));

            Button nextArrow = UIRuntime.CreateButton(canvas.transform, "SkinsNext", ">", new Color(0.17f, 0.19f, 0.32f, 0.92f), () => ScrollSkins(1));
            UIRuntime.SetRect(nextArrow.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(arrowX, rowCenterY), new Vector2(72f, 72f));
        }

        GameObject bottomGO = new GameObject("BottomActions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        bottomGO.transform.SetParent(canvas.transform, false);
        RectTransform bottomRect = bottomGO.GetComponent<RectTransform>();
        UIRuntime.SetRect(bottomRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(920f, 86f));

        HorizontalLayoutGroup bottomLayout = bottomGO.GetComponent<HorizontalLayoutGroup>();
        bottomLayout.spacing = 30f;
        bottomLayout.childAlignment = TextAnchor.MiddleCenter;
        bottomLayout.childControlWidth = true;
        bottomLayout.childControlHeight = true;
        bottomLayout.childForceExpandWidth = false;
        bottomLayout.childForceExpandHeight = false;

        Button difficulty = UIRuntime.CreateButton(bottomRect, "DifficultyButton", "Normal Mode", new Color(0.2f, 0.24f, 0.4f, 1f), OnDifficultyClicked);
        LayoutElement difficultyLayout = difficulty.gameObject.AddComponent<LayoutElement>();
        difficultyLayout.preferredWidth = 440f;
        difficultyLayout.preferredHeight = 86f;
        difficultyLabel = difficulty.GetComponentInChildren<Text>();
        if (difficultyLabel != null) difficultyLabel.fontSize = 28;

        Button adminButton = UIRuntime.CreateButton(bottomRect, "AdminCodeButton", "Admin Code", new Color(0.4f, 0.15f, 0.24f, 1f), OpenAdminPanel);
        LayoutElement adminLayout = adminButton.gameObject.AddComponent<LayoutElement>();
        adminLayout.preferredWidth = 440f;
        adminLayout.preferredHeight = 86f;
        Text adminLabel = adminButton.GetComponentInChildren<Text>();
        if (adminLabel != null) adminLabel.fontSize = 28;

        toastText = UIRuntime.CreateText(canvas.transform, "Toast", "", 30, successColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(toastText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 42f), new Vector2(1400f, 46f));
        toastText.fontStyle = FontStyle.Bold;
        UIRuntime.AddShadow(toastText, new Color(0f, 0f, 0f, 0.7f), new Vector2(0f, -2f));
        toastText.gameObject.SetActive(false);

        BuildAdminPanel();
    }

    private void CreateSkinCard(RectTransform parent, int index)
    {
        GameObject cardGO = new GameObject("SkinCard" + index, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        cardGO.transform.SetParent(parent, false);

        Image background = cardGO.GetComponent<Image>();
        background.sprite = UIRuntime.RoundedSprite;
        background.type = Image.Type.Sliced;
        background.color = cardColor;
        background.raycastTarget = false;

        LayoutElement layout = cardGO.GetComponent<LayoutElement>();
        layout.preferredWidth = 440f;
        layout.preferredHeight = 520f;
        layout.minWidth = 440f;
        layout.minHeight = 520f;

        Image glow = UIRuntime.CreateImage(cardGO.transform, "Glow", UIRuntime.CircleSprite, new Color(accentColor.r, accentColor.g, accentColor.b, 0.1f));
        UIRuntime.SetRect(glow.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(320f, 320f));

        Image previewFrame = UIRuntime.CreateImage(cardGO.transform, "PreviewFrame", UIRuntime.RoundedSprite, new Color(0.07f, 0.08f, 0.15f, 1f), Image.Type.Sliced);
        UIRuntime.SetRect(previewFrame.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(370f, 280f));

        Image preview = UIRuntime.CreateImage(previewFrame.transform, "Preview", null, Color.white);
        UIRuntime.Stretch(preview.rectTransform, 22f, 22f, 22f, 22f);
        preview.preserveAspect = true;

        Text previewHint = UIRuntime.CreateText(previewFrame.transform, "Hint", "PREVIEW", 26, new Color(1f, 1f, 1f, 0.18f), TextAnchor.MiddleCenter);
        UIRuntime.Stretch(previewHint.rectTransform);
        previewHint.fontStyle = FontStyle.Bold;

        Text nameText = UIRuntime.CreateText(cardGO.transform, "Name", "Skin " + (index + 1), 36, textColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(nameText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -82f), new Vector2(390f, 50f));
        nameText.fontStyle = FontStyle.Bold;

        Image badge = UIRuntime.CreateImage(cardGO.transform, "SelectedBadge", UIRuntime.RoundedSprite, successColor, Image.Type.Sliced);
        UIRuntime.SetRect(badge.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-16f, -16f), new Vector2(150f, 38f));

        Text badgeLabel = UIRuntime.CreateText(badge.transform, "Label", "SELECTED", 22, new Color(0.04f, 0.1f, 0.06f, 1f), TextAnchor.MiddleCenter);
        UIRuntime.Stretch(badgeLabel.rectTransform);
        badgeLabel.fontStyle = FontStyle.Bold;

        Button button = UIRuntime.CreateButton(cardGO.transform, "SkinButton", "EQUIP", accentColor, null);
        UIRuntime.SetRect(button.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 54f), new Vector2(340f, 70f));

        Text buttonLabel = button.GetComponentInChildren<Text>();
        if (buttonLabel != null) buttonLabel.fontSize = 28;

        int captured = index;
        button.onClick.AddListener(() => OnSkinClicked(captured));

        cards.Add(new SkinCard
        {
            index = index,
            background = background,
            preview = preview,
            previewHint = previewHint,
            nameText = nameText,
            button = button,
            buttonLabel = buttonLabel,
            selectedBadge = badge.gameObject
        });
    }

    private void BuildAdminPanel()
    {
        Image overlay = UIRuntime.CreateImage(canvas.transform, "AdminOverlay", UIRuntime.WhiteSprite, new Color(0f, 0f, 0f, 0.75f));
        UIRuntime.Stretch(overlay.rectTransform);
        overlay.raycastTarget = true;
        adminPanel = overlay.gameObject;

        Image panel = UIRuntime.CreateImage(overlay.transform, "AdminPanel", UIRuntime.RoundedSprite, panelColor, Image.Type.Sliced);
        UIRuntime.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(920f, 580f));
        panel.raycastTarget = true;
        UIRuntime.AddShadow(panel, new Color(0f, 0f, 0f, 0.6f), new Vector2(0f, -10f));

        Image accent = UIRuntime.CreateImage(panel.transform, "Accent", UIRuntime.WhiteSprite, dangerColor);
        UIRuntime.SetRect(accent.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 6f));

        Text title = UIRuntime.CreateText(panel.transform, "Title", "ADMIN ACCESS", 52, textColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(800f, 64f));
        title.fontStyle = FontStyle.Bold;
        UIRuntime.AddShadow(title, new Color(0f, 0f, 0f, 0.5f), new Vector2(0f, -2f));

        Text description = UIRuntime.CreateText(panel.transform, "Description", "Enter the 4-digit admin code.", 26, mutedTextColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(description.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(800f, 36f));

        attemptsText = UIRuntime.CreateText(panel.transform, "Attempts", "Attempts left: 3", 26, goldColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(attemptsText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -162f), new Vector2(800f, 36f));
        attemptsText.fontStyle = FontStyle.Bold;

        GameObject inputGO = new GameObject("CodeInput", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(InputField));
        inputGO.transform.SetParent(panel.transform, false);

        Image inputBackground = inputGO.GetComponent<Image>();
        inputBackground.sprite = UIRuntime.RoundedSprite;
        inputBackground.type = Image.Type.Sliced;
        inputBackground.color = new Color(0.06f, 0.07f, 0.13f, 1f);
        inputBackground.raycastTarget = true;

        RectTransform inputRect = inputGO.GetComponent<RectTransform>();
        UIRuntime.SetRect(inputRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(420f, 84f));

        codeInput = inputGO.GetComponent<InputField>();
        codeInput.targetGraphic = inputBackground;
        codeInput.lineType = InputField.LineType.SingleLine;
        codeInput.contentType = InputField.ContentType.IntegerNumber;
        codeInput.characterLimit = 4;
        codeInput.characterValidation = InputField.CharacterValidation.Integer;
        codeInput.caretColor = accentColor;
        codeInput.selectionColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.4f);

        Text inputText = UIRuntime.CreateText(inputGO.transform, "Text", "", 44, textColor, TextAnchor.MiddleCenter);
        UIRuntime.Stretch(inputText.rectTransform, 18f, 18f, 6f, 6f);
        inputText.supportRichText = false;
        codeInput.textComponent = inputText;

        Text placeholder = UIRuntime.CreateText(inputGO.transform, "Placeholder", "ENTER CODE", 30, new Color(1f, 1f, 1f, 0.3f), TextAnchor.MiddleCenter);
        UIRuntime.Stretch(placeholder.rectTransform, 18f, 18f, 6f, 6f);
        placeholder.fontStyle = FontStyle.Italic;
        codeInput.placeholder = placeholder;

        adminSubmit = UIRuntime.CreateButton(panel.transform, "SubmitButton", "UNLOCK", accentColor, SubmitCode);
        UIRuntime.SetRect(adminSubmit.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -80f), new Vector2(420f, 80f));
        adminSubmitLabel = adminSubmit.GetComponentInChildren<Text>();
        if (adminSubmitLabel != null) adminSubmitLabel.fontSize = 30;

        adminStatus = UIRuntime.CreateText(panel.transform, "Status", "", 26, mutedTextColor, TextAnchor.MiddleCenter);
        UIRuntime.SetRect(adminStatus.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -170f), new Vector2(820f, 60f));

        Button close = UIRuntime.CreateButton(panel.transform, "CloseButton", "X", new Color(0.35f, 0.12f, 0.18f, 1f), CloseAdminPanel);
        UIRuntime.SetRect(close.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-18f, -18f), new Vector2(56f, 56f));

        adminPanel.SetActive(false);
    }

    private void RefreshAll()
    {
        RefreshCoins();
        RefreshDifficulty();
        RefreshSkins();
    }

    private void RefreshCoins()
    {
        if (coinsText != null && manager != null)
            coinsText.text = manager.GetCoins().ToString();
    }

    private void RefreshDifficulty()
    {
        if (difficultyLabel == null || manager == null) return;

        if (manager.EasyMode)
        {
            difficultyLabel.text = "Normal Mode\n<size=20><color=#7CF7A0>Current: EASY</color></size>";
        }
        else
        {
            difficultyLabel.text = "Easy Mode\n<size=20><color=#FF6A77>Current: NORMAL</color></size>";
        }
    }

    private void RefreshSkins()
    {
        if (manager == null) return;

        for (int i = 0; i < cards.Count; i++)
        {
            SkinCard card = cards[i];
            GameSettingsManager.SkinOption skin = manager.GetSkin(card.index);
            string skinName = skin != null && !string.IsNullOrEmpty(skin.displayName) ? skin.displayName : "Skin " + (card.index + 1);

            if (card.nameText != null) card.nameText.text = skinName;

            bool hasPreview = skin != null && skin.idleSprite != null;
            card.preview.sprite = hasPreview ? skin.idleSprite : null;
            card.preview.enabled = hasPreview;
            if (card.previewHint != null) card.previewHint.gameObject.SetActive(!hasPreview);

            bool unlocked = manager.IsUnlocked(card.index);
            bool selected = manager.SelectedIndex == card.index;

            if (unlocked)
            {
                card.buttonLabel.text = skinName;
                card.buttonLabel.color = selected ? new Color(0.04f, 0.1f, 0.06f, 1f) : textColor;
                card.button.image.color = selected ? successColor : accentColor;
            }
            else
            {
                int price = skin != null ? skin.price : 0;
                card.buttonLabel.text = "Coins: " + price;
                card.buttonLabel.color = goldColor;
                card.button.image.color = new Color(0.24f, 0.2f, 0.13f, 1f);
            }

            card.background.color = selected ? new Color(0.2f, 0.32f, 0.45f, 1f) : cardColor;
            card.selectedBadge.SetActive(selected);
        }
    }

    private void ScrollSkins(int direction)
    {
        if (skinScroll == null || skinScroll.content == null || skinScroll.viewport == null) return;

        float scrollable = skinScroll.content.rect.width - skinScroll.viewport.rect.width;
        if (scrollable <= 0f) return;

        float step = (440f + 46f) / scrollable;
        skinScroll.StopMovement();
        skinScroll.horizontalNormalizedPosition = Mathf.Clamp01(skinScroll.horizontalNormalizedPosition + direction * step);
    }

    private void OnSkinClicked(int index)
    {
        if (manager == null) return;

        GameSettingsManager.SkinOption skin = manager.GetSkin(index);
        if (skin == null)
        {
            ShowToast("This skin is not configured yet.", dangerColor);
            return;
        }

        if (!manager.IsUnlocked(index))
        {
            if (manager.GetCoins() < skin.price)
            {
                ShowToast("Not enough coins. You need " + skin.price + ".", dangerColor);
                return;
            }

            manager.PurchaseOrSelectSkin(index);
            ShowToast("Skin unlocked and equipped!", successColor);
        }
        else
        {
            manager.SelectSkin(index);
            ShowToast(skin.displayName + " equipped.", successColor);
        }

        RefreshAll();
    }

    private void OnDifficultyClicked()
    {
        if (manager == null) return;

        manager.ToggleDifficulty();
        RefreshDifficulty();

        if (manager.EasyMode)
            ShowToast("Easy Mode enabled. Player now have 3 Lives", successColor);
        else
            ShowToast("Normal Mode enabled. Touching a trap is instant death.", goldColor);
    }

    private void OnBackClicked()
    {
        if (string.IsNullOrEmpty(backScene)) return;
        SceneManager.LoadScene(backScene);
    }

    private void OpenAdminPanel()
    {
        if (adminPanel == null) return;

        adminGranted = false;
        adminPanel.SetActive(true);
        codeInput.text = "";
        adminStatus.text = "";
        adminStatus.color = mutedTextColor;
        RefreshAdminState();
        codeInput.Select();
        codeInput.ActivateInputField();
    }

    private void CloseAdminPanel()
    {
        if (adminPanel != null) adminPanel.SetActive(false);
    }

    private void RefreshAdminState()
    {
        if (manager == null) return;

        int secondsLeft;
        bool locked = manager.IsAdminLocked(out secondsLeft);

        if (locked)
        {
            adminStatus.text = "Locked. Try again in " + GameSettingsManager.FormatTime(secondsLeft) + ".";
            adminStatus.color = dangerColor;
            codeInput.interactable = false;
            adminSubmit.interactable = false;
            adminSubmitLabel.text = "LOCKED";

            attemptsText.text = "Attempts left: 0";
            attemptsText.color = dangerColor;
            return;
        }

        int attemptsLeft = manager.AdminAttemptsLeft;
        attemptsText.text = "Attempts left: " + attemptsLeft;
        attemptsText.color = attemptsLeft <= 1 ? dangerColor : goldColor;

        codeInput.interactable = true;
        adminSubmit.interactable = true;
        adminSubmitLabel.text = "UNLOCK";
    }

    private void SubmitCode()
    {
        if (manager == null || adminGranted) return;

        int secondsLeft;
        if (manager.IsAdminLocked(out secondsLeft))
        {
            RefreshAdminState();
            return;
        }

        string message;
        bool success = manager.TryAdminCode(codeInput.text, out message);

        adminStatus.text = message;
        adminStatus.color = success ? successColor : dangerColor;

        if (success)
        {
            adminGranted = true;
            codeInput.interactable = false;
            adminSubmit.interactable = false;
            adminSubmitLabel.text = "GRANTED";
            StartCoroutine(LoadAdminAfterDelay());
            return;
        }

        RefreshAdminState();
        codeInput.text = "";
        codeInput.Select();
        codeInput.ActivateInputField();
    }

    private IEnumerator LoadAdminAfterDelay()
    {
        yield return new WaitForSeconds(0.7f);
        if (!string.IsNullOrEmpty(adminScene))
            SceneManager.LoadScene(adminScene);
    }

    private void ShowToast(string message, Color color)
    {
        if (toastText == null) return;

        toastText.text = message;
        toastText.color = color;
        toastText.gameObject.SetActive(true);

        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastRoutine = StartCoroutine(HideToast());
    }

    private IEnumerator HideToast()
    {
        yield return new WaitForSeconds(2.2f);
        if (toastText != null) toastText.gameObject.SetActive(false);
        toastRoutine = null;
    }
}

public static class UIRuntime
{
    private static Font cachedFont;
    private static Sprite whiteSprite;
    private static Sprite roundedSprite;
    private static Sprite circleSprite;

    public static Font Font
    {
        get
        {
            if (cachedFont == null)
            {
                cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (cachedFont == null) cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            return cachedFont;
        }
    }

    public static Sprite WhiteSprite
    {
        get
        {
            if (whiteSprite == null)
            {
                Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                texture.name = "RuntimeWhite";
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                Color[] pixels = new Color[16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
                texture.SetPixels(pixels);
                texture.Apply();
                whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
                whiteSprite.name = "RuntimeWhiteSprite";
            }
            return whiteSprite;
        }
    }

    public static Sprite RoundedSprite
    {
        get
        {
            if (roundedSprite == null)
            {
                const int size = 64;
                const float radius = 16f;
                Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                texture.name = "RuntimeRounded";
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float alpha = RoundedAlpha(x, y, size, size, radius);
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }

                texture.Apply();
                Vector4 border = new Vector4(radius, radius, radius, radius);
                roundedSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, border);
                roundedSprite.name = "RuntimeRoundedSprite";
            }
            return roundedSprite;
        }
    }

    public static Sprite CircleSprite
    {
        get
        {
            if (circleSprite == null)
            {
                const int size = 128;
                Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                texture.name = "RuntimeCircle";
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;

                Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
                float radius = size * 0.5f;

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float distance = Vector2.Distance(new Vector2(x, y), center);
                        float alpha = Mathf.Clamp01(1f - distance / radius);
                        alpha *= alpha;
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }

                texture.Apply();
                circleSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
                circleSprite.name = "RuntimeCircleSprite";
            }
            return circleSprite;
        }
    }

    public static Sprite GradientSprite(Color top, Color bottom)
    {
        const int height = 256;
        Texture2D texture = new Texture2D(1, height, TextureFormat.RGBA32, false);
        texture.name = "RuntimeGradient";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < height; y++)
        {
            float t = y / (height - 1f);
            texture.SetPixel(0, y, Color.Lerp(bottom, top, t));
        }

        texture.Apply();
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, height), new Vector2(0.5f, 0.5f), 100f);
        sprite.name = "RuntimeGradientSprite";
        return sprite;
    }

    public static Canvas CreateCanvas(string name, int sortingOrder)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return canvas;
    }

    public static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        go.name = "EventSystem";
    }

    public static Image CreateImage(Transform parent, string name, Sprite sprite, Color color, Image.Type type = Image.Type.Simple)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = type;
        image.raycastTarget = false;
        return image;
    }

    public static Text CreateText(Transform parent, string name, string content, int fontSize, Color color, TextAnchor alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);

        Text text = go.GetComponent<Text>();
        text.font = Font;
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        text.supportRichText = true;
        return text;
    }

    public static Button CreateButton(Transform parent, string name, string label, Color background, UnityAction onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = RoundedSprite;
        image.type = Image.Type.Sliced;
        image.color = background;
        image.raycastTarget = true;

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.88f, 0.92f, 1f, 1f);
        colors.pressedColor = new Color(0.7f, 0.74f, 0.88f, 1f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        Text labelText = CreateText(go.transform, "Label", label, 32, Color.white, TextAnchor.MiddleCenter);
        Stretch(labelText.rectTransform, 14f, 14f, 8f, 8f);
        labelText.fontStyle = FontStyle.Bold;
        AddShadow(labelText, new Color(0f, 0f, 0f, 0.5f), new Vector2(0f, -2f));

        if (onClick != null) button.onClick.AddListener(onClick);
        return button;
    }

    public static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
    }

    public static void Stretch(RectTransform rect, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    public static Shadow AddShadow(Graphic graphic, Color color, Vector2 distance)
    {
        Shadow shadow = graphic.gameObject.AddComponent<Shadow>();
        shadow.effectColor = color;
        shadow.effectDistance = distance;
        shadow.useGraphicAlpha = true;
        return shadow;
    }

    public static Outline AddOutline(Graphic graphic, Color color, Vector2 distance)
    {
        Outline outline = graphic.gameObject.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = distance;
        outline.useGraphicAlpha = true;
        return outline;
    }

    private static float RoundedAlpha(int x, int y, int width, int height, float radius)
    {
        float px = x + 0.5f;
        float py = y + 0.5f;
        float cx = Mathf.Clamp(px, radius, width - radius);
        float cy = Mathf.Clamp(py, radius, height - radius);
        float dx = px - cx;
        float dy = py - cy;
        float distance = Mathf.Sqrt(dx * dx + dy * dy);
        return Mathf.Clamp01(radius - distance + 0.5f);
    }
}
