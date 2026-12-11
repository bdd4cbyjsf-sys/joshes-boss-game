using UnityEngine;

public class FlashingLight : MonoBehaviour
{
    public float minAlpha = 0.05f;
    public float maxAlpha = 0.9f;
    public float minInterval = 0.05f;
    public float maxInterval = 0.5f;
    public float minScale = 0.8f;
    public float maxScale = 1.4f;
    public Color colorA = new Color(1f, 0.95f, 0.75f, 1f);
    public Color colorB = new Color(1f, 0.3f, 0.2f, 1f);

    private SpriteRenderer sr;
    private float timer;
    private float interval;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        PickNext();
        Apply();
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        PickNext();
        Apply();
    }

    private void PickNext()
    {
        interval = Random.Range(minInterval, maxInterval);
        timer = interval;
    }

    private void Apply()
    {
        if (sr == null) return;

        float t = Random.value;
        Color c = Color.Lerp(colorA, colorB, Random.value * 0.35f);
        c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
        sr.color = c;

        float s = Random.Range(minScale, maxScale);
        Vector3 baseScale = transform.localScale;
        float signX = Mathf.Sign(baseScale.x == 0f ? 1f : baseScale.x);
        transform.localScale = new Vector3(s * signX, s, 1f);
    }
}
