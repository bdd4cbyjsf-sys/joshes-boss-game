using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardRevealGame : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite idleSprite;
    public Sprite clickedSprite;
    public Sprite redSprite;
    public Sprite greenSprite;

    [Header("Reveal Colors")]
    public Color redColor = new Color(0.85f, 0.1f, 0.1f, 1f);
    public Color greenColor = new Color(0.1f, 0.8f, 0.2f, 1f);

    [Header("Canvas")]
    public bool configureCanvasScaler = true;
    public Vector2 referenceResolution = new Vector2(1280f, 800f);

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip badSound;
    public AudioClip goodSound;
    public AudioSource audioSource;

    [Header("Layout")]
    public int columns = 3;
    public Vector2 cardSize = new Vector2(200f, 200f);
    public Vector2 spacing = new Vector2(30f, 30f);
    public float revealPadding = 20f;

    [Header("Timing")]
    public float fadeDuration = 2f;
    public float resultHold = 0.75f;
    public float cooldown = 5f;

    [Header("Chance")]
    [Range(0f, 1f)]
    public float redChance = 0.5f;

    [Header("Scale Effect")]
    public SlowGrow scaleTarget;
    public float badGrowthMultiplier = 1.5f;
    public float goodGrowthMultiplier = 0.5f;

    private const int CardCount = 6;

    private class Card
    {
        public Image image;
        public Image reveal;
        public Button button;
        public bool busy;
    }

    private Card[] cards;
    private bool coolingDown;

    void Start()
    {
        EnsureEventSystem();
        EnsureAudioSource();
        ConfigureCanvas();
        BuildCards();
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private void EnsureAudioSource()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    private void ConfigureCanvas()
    {
        if (!configureCanvasScaler) return;

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

    private void BuildCards()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        RectTransform parentRect = canvas != null ? canvas.GetComponent<RectTransform>() : transform as RectTransform;

        if (parentRect == null)
        {
            Debug.LogError("CardRevealGame needs to be placed under a Canvas.");
            return;
        }

        int rows = Mathf.CeilToInt((float)CardCount / columns);
        float gridWidth = columns * cardSize.x + (columns - 1) * spacing.x;
        float gridHeight = rows * cardSize.y + (rows - 1) * spacing.y;

        cards = new Card[CardCount];

        for (int i = 0; i < CardCount; i++)
        {
            int col = i % columns;
            int row = i / columns;

            GameObject cardGO = new GameObject("Card_" + i, typeof(RectTransform), typeof(Image), typeof(Button));
            cardGO.transform.SetParent(parentRect, false);

            RectTransform cardRect = cardGO.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.pivot = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = cardSize;
            cardRect.anchoredPosition = new Vector2(
                -gridWidth * 0.5f + cardSize.x * 0.5f + col * (cardSize.x + spacing.x),
                gridHeight * 0.5f - cardSize.y * 0.5f - row * (cardSize.y + spacing.y));

            Image cardImage = cardGO.GetComponent<Image>();
            cardImage.sprite = idleSprite;
            cardImage.preserveAspect = true;
            cardImage.raycastTarget = true;

            GameObject revealGO = new GameObject("Reveal", typeof(RectTransform), typeof(Image));
            revealGO.transform.SetParent(cardRect, false);

            RectTransform revealRect = revealGO.GetComponent<RectTransform>();
            revealRect.anchorMin = Vector2.zero;
            revealRect.anchorMax = Vector2.one;
            revealRect.offsetMin = new Vector2(revealPadding, revealPadding);
            revealRect.offsetMax = new Vector2(-revealPadding, -revealPadding);

            Image revealImage = revealGO.GetComponent<Image>();
            revealImage.preserveAspect = true;
            revealImage.raycastTarget = false;
            revealImage.color = new Color(1f, 1f, 1f, 0f);
            revealGO.SetActive(false);

            Button button = cardGO.GetComponent<Button>();
            button.targetGraphic = cardImage;
            button.transition = Selectable.Transition.None;

            Navigation nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;

            Card card = new Card
            {
                image = cardImage,
                reveal = revealImage,
                button = button
            };
            cards[i] = card;

            int index = i;
            button.onClick.AddListener(() => OnCardClicked(cards[index]));
        }
    }

    private void OnCardClicked(Card card)
    {
        if (coolingDown || card == null || card.busy) return;
        StartCoroutine(PlayCard(card));
    }

    private IEnumerator PlayCard(Card card)
    {
        coolingDown = true;
        card.busy = true;
        SetAllInteractable(false);

        float startTime = Time.time;

        card.image.sprite = clickedSprite;
        PlaySound(clickSound);

        bool isRed = Random.value < redChance;
        Color revealColor = isRed ? redColor : greenColor;
        card.reveal.sprite = isRed ? redSprite : greenSprite;
        card.reveal.color = new Color(revealColor.r, revealColor.g, revealColor.b, 0f);
        card.reveal.gameObject.SetActive(true);

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / fadeDuration);
            card.reveal.color = new Color(revealColor.r, revealColor.g, revealColor.b, alpha);
            yield return null;
        }

        card.reveal.color = new Color(revealColor.r, revealColor.g, revealColor.b, 1f);

        PlaySound(isRed ? badSound : goodSound);
        ApplyScaleEffect(isRed);

        yield return new WaitForSeconds(resultHold);

        card.image.sprite = idleSprite;
        card.reveal.gameObject.SetActive(false);
        card.reveal.color = new Color(revealColor.r, revealColor.g, revealColor.b, 0f);
        card.busy = false;

        float remaining = cooldown - (Time.time - startTime);
        if (remaining > 0f)
            yield return new WaitForSeconds(remaining);

        SetAllInteractable(true);
        coolingDown = false;
    }

    private void ApplyScaleEffect(bool isRed)
    {
        if (scaleTarget == null)
            scaleTarget = FindObjectOfType<SlowGrow>();

        if (scaleTarget == null) return;

        if (isRed)
            scaleTarget.growthPerSecond *= badGrowthMultiplier;
        else
            scaleTarget.growthPerSecond *= goodGrowthMultiplier;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null) return;
        audioSource.PlayOneShot(clip);
    }

    private void SetAllInteractable(bool value)
    {
        if (cards == null) return;

        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i] != null && cards[i].button != null)
                cards[i].button.interactable = value;
        }
    }
}
