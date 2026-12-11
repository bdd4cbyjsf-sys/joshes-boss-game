
using System.Collections;
using UnityEngine;

public class PanelFade : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private float fadeDuration = 1.3f;

    private CanvasGroup canvasGroup;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        canvasGroup = targetObject.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = targetObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        if (canvasGroup == null)
            return;

        canvasGroup.alpha = 1f;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        fadeCoroutine = null;
    }
}
