using UnityEngine;

public class BlinkSprite : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private float timer = 0f;
    private float interval = 0.35f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("No SpriteRenderer found on this GameObject.");
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled; // Toggle visibility
            timer = 0f;
        }
    }
}
