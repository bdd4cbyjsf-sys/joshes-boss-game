
using UnityEngine;
using System.Collections;

public class SizeChanger : MonoBehaviour
{
    public float scaleDuration = 2f;
    public float waitTime = 3f;

    private Vector3 originalScale;
    private Coroutine sizeRoutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        if (sizeRoutine != null)
            StopCoroutine(sizeRoutine);

        sizeRoutine = StartCoroutine(ChangeSize());
    }

    private IEnumerator ChangeSize()
    {
        // Increase to double size over 2 seconds
        yield return ScaleTo(originalScale * 2f, scaleDuration);

        // Stay at double size for 3 seconds
        yield return new WaitForSeconds(waitTime);

        // Return to original size
        yield return ScaleTo(originalScale, scaleDuration);

        sizeRoutine = null;
    }

    private IEnumerator ScaleTo(Vector3 targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            transform.localScale = Vector3.Lerp(
                startScale,
                targetScale,
                progress
            );

            yield return null;
        }

        transform.localScale = targetScale;
    }
}
