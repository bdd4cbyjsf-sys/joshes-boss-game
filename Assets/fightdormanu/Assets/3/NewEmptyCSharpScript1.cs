
using UnityEngine;
using System.Collections;

public class SpriteFlash : MonoBehaviour
{
    public float flashSpeed = 0.05f;

    private SpriteRenderer spriteRenderer;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        flashCoroutine = StartCoroutine(Flash());
    }

    private void OnDisable()
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;
    }

    private IEnumerator Flash()
    {
        while (true)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(flashSpeed);
        }
    }
}
