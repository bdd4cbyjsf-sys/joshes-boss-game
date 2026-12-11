
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIImageEnableMove : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private GameObject pos2;
    [SerializeField] private float moveDuration = 0.5f;

    private RectTransform rectTransform;
    private Vector3 originPosition;
    private Coroutine moveCoroutine;
    private bool wasEnabled;

    private void Awake()
    {
        rectTransform = targetObject.GetComponent<RectTransform>();
        originPosition = rectTransform.position;
        wasEnabled = targetObject.activeInHierarchy;
    }

    private void Update()
    {
        bool isEnabled = targetObject.activeInHierarchy;

        if (isEnabled && !wasEnabled)
        {
            rectTransform.position = originPosition;

            if (moveCoroutine != null)
                StopCoroutine(moveCoroutine);

            moveCoroutine = StartCoroutine(MoveToPos2());
        }
        else if (!isEnabled && wasEnabled)
        {
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
                moveCoroutine = null;
            }

            rectTransform.position = originPosition;
        }

        wasEnabled = isEnabled;
    }

    private IEnumerator MoveToPos2()
    {
        Vector3 start = originPosition;
        Vector3 target = pos2.transform.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            rectTransform.position = Vector3.Lerp(
                start, target, Mathf.Clamp01(elapsed / moveDuration));
            yield return null;
        }

        rectTransform.position = target;
        moveCoroutine = null;
    }
}
