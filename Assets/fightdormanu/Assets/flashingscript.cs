using UnityEngine;

public class flashingscript : MonoBehaviour
{
    public float flashInterval = 0.6f;
    private SpriteRenderer[] spriteRenderers;

    private void Awake()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    private void OnEnable()
    {
        if (spriteRenderers == null)
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        InvokeRepeating(nameof(Flash), flashInterval, flashInterval);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Flash));
    }

    private void Flash()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            spriteRenderers[i].enabled = !spriteRenderers[i].enabled;
        }
    }
}
