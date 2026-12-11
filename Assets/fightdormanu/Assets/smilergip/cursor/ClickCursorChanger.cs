using UnityEngine;
using UnityEngine.EventSystems;

public class AdvancedCursorController : MonoBehaviour
{
    [Header("Cursor Textures")]
    public Texture2D normalCursor;
    public Texture2D clickCursor;

    [Header("Cursor Settings")]
    public float cursorScale = 1.0f;
    public Vector2 hotspot = Vector2.zero;

    [Header("Audio")]
    public AudioClip clickSound;   // If null, a procedural sound will be generated
    private AudioSource audioSource;

    private bool isClicking = false;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (clickSound == null)
            clickSound = GenerateClickSound();

        // Apply cursor early (some Unity versions ignore this)
        ApplyCursor(normalCursor);
    }

    private void Start()
    {
        // Apply again after Unity fully loads the scene
        // This GUARANTEES the cursor appears at startup.
        ApplyCursor(normalCursor);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isClicking = true;
            ApplyCursor(clickCursor);
            TryPlayClickSound();
        }

        if (Input.GetMouseButtonUp(0))
        {
            isClicking = false;
            ApplyCursor(normalCursor);
        }
    }

    private void ApplyCursor(Texture2D source)
    {
        if (source == null) return;

        Texture2D scaled = ScaleTexture(source, cursorScale);
        Cursor.SetCursor(scaled, hotspot, CursorMode.ForceSoftware);
        Cursor.visible = true;  // Safety line
    }

    private void TryPlayClickSound()
    {
        if (!clickSound) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit == null)
            audioSource.PlayOneShot(clickSound);
    }

    // ---- PROCEDURAL CLICK SOUND ----
    private AudioClip GenerateClickSound(float volume = 0.5f)
    {
        int sampleRate = 44100;
        int length = Mathf.RoundToInt(sampleRate * 0.03f);
        float[] data = new float[length];

        for (int i = 0; i < length; i++)
        {
            float decay = 1f - (i / (float)length);
            data[i] = (Random.value * 2f - 1f) * decay * volume;
        }

        AudioClip clip = AudioClip.Create("GeneratedClick", length, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    // ---- SCALE CURSOR TEXTURE ----
    private Texture2D ScaleTexture(Texture2D source, float scale)
    {
        if (scale == 1f) return source;

        int w = Mathf.Max(2, Mathf.RoundToInt(source.width * scale));
        int h = Mathf.Max(2, Mathf.RoundToInt(source.height * scale));

        Texture2D result = new Texture2D(w, h, source.format, false);
        Color[] pixels = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)w;
                float v = y / (float)h;
                pixels[y * w + x] = source.GetPixelBilinear(u, v);
            }
        }

        result.SetPixels(pixels);
        result.Apply();
        return result;
    }
}
