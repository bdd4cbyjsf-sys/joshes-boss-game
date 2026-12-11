
using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class RandomVideoLayout2D : MonoBehaviour
{
    [Header("Drag Video Players Here")]
    public VideoPlayer videoPlayer1;
    public VideoPlayer videoPlayer2;

    [Header("Settings")]
    public float switchInterval = 13f;
    public float transitionSpeed = 5f;

    [Header("Layout Spacing")]
    public float sideBySideSpacing = 400f;
    public float overUnderSpacing = 250f;

    private RectTransform rect1;
    private RectTransform rect2;

    private Vector2 originalPos1;
    private Vector2 originalPos2;
    private Vector3 originalScale1;
    private Vector3 originalScale2;

    private Vector2 targetPos1;
    private Vector2 targetPos2;
    private Vector3 targetScale1;
    private Vector3 targetScale2;

    void Start()
    {
        if (videoPlayer1 == null || videoPlayer2 == null)
        {
            Debug.LogError("Assign both Video Players in the Inspector!");
            enabled = false;
            return;
        }

        rect1 = videoPlayer1.GetComponent<RectTransform>();
        rect2 = videoPlayer2.GetComponent<RectTransform>();

        if (rect1 == null || rect2 == null)
        {
            Debug.LogError(
                "Both Video Players must be UI objects with RectTransforms."
            );
            enabled = false;
            return;
        }

        originalPos1 = rect1.anchoredPosition;
        originalPos2 = rect2.anchoredPosition;

        originalScale1 = rect1.localScale;
        originalScale2 = rect2.localScale;

        targetPos1 = originalPos1;
        targetPos2 = originalPos2;
        targetScale1 = originalScale1;
        targetScale2 = originalScale2;

        StartCoroutine(LayoutLoop());
    }

    IEnumerator LayoutLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(switchInterval);

            int layout = Random.Range(0, 3);

            switch (layout)
            {
                case 0:
                    // NONE: restore original layout
                    targetPos1 = originalPos1;
                    targetPos2 = originalPos2;
                    targetScale1 = originalScale1;
                    targetScale2 = originalScale2;
                    Debug.Log("Layout: None");
                    break;

                case 1:
                    // SIDE BY SIDE
                    targetPos1 = new Vector2(
                        -sideBySideSpacing / 2f, 0);
                    targetPos2 = new Vector2(
                        sideBySideSpacing / 2f, 0);

                    targetScale1 = originalScale1 * 0.5f;
                    targetScale2 = originalScale2 * 0.5f;
                    Debug.Log("Layout: Side by Side");
                    break;

                case 2:
                    // OVER UNDER
                    targetPos1 = new Vector2(
                        0, overUnderSpacing / 2f);
                    targetPos2 = new Vector2(
                        0, -overUnderSpacing / 2f);

                    targetScale1 = originalScale1 * 0.5f;
                    targetScale2 = originalScale2 * 0.5f;
                    Debug.Log("Layout: Over Under");
                    break;
            }
        }
    }

    void Update()
    {
        if (rect1 == null || rect2 == null) return;

        rect1.anchoredPosition = Vector2.Lerp(
            rect1.anchoredPosition,
            targetPos1,
            Time.deltaTime * transitionSpeed
        );

        rect2.anchoredPosition = Vector2.Lerp(
            rect2.anchoredPosition,
            targetPos2,
            Time.deltaTime * transitionSpeed
        );

        rect1.localScale = Vector3.Lerp(
            rect1.localScale,
            targetScale1,
            Time.deltaTime * transitionSpeed
        );

        rect2.localScale = Vector3.Lerp(
            rect2.localScale,
            targetScale2,
            Time.deltaTime * transitionSpeed
        );
    }
}
