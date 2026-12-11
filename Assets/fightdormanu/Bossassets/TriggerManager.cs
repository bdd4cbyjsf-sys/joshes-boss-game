
using UnityEngine;

public class TriggerChange : MonoBehaviour
{
    [Header("Object 2 - Trigger Target")]
    public GameObject object2;

    [Header("New Sprite for Object 1")]
    public Sprite newSprite;

    [Header("Object 3 - Enable on Touch")]
    public GameObject object3;

    private SpriteRenderer spriteRenderer;
    private Sprite originalSprite;
    private bool hasTriggered = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalSprite = spriteRenderer.sprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered)
            return;

        if (object2 != null && other.gameObject == object2)
        {
            hasTriggered = true;

            if (spriteRenderer != null && newSprite != null)
            {
                spriteRenderer.sprite = newSprite;
            }

            if (object3 != null)
            {
                object3.SetActive(true);
            }
        }
    }

    private void OnDisable()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = originalSprite;
        }

        hasTriggered = false;
    }

    private void OnEnable()
    {
        if (spriteRenderer != null && originalSprite != null)
        {
            spriteRenderer.sprite = originalSprite;
        }
    }
}
