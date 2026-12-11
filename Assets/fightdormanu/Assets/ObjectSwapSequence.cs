using System.Collections;
using UnityEngine;

public class ObjectSwapSequence : MonoBehaviour
{
    [Header("Objects")]
    public GameObject object1;
    public GameObject object2;

    [Header("Optional Target")]
    [Tooltip("Optional transform to use as the move target. If empty, Object 1's position is used.")]
    public Transform position1;

    [Header("Timing")]
    public float delay = 12f;
    public float moveDuration = 1f;

    private void Start()
    {
        StartCoroutine(SequenceRoutine());
    }

    private IEnumerator SequenceRoutine()
    {
        yield return new WaitForSeconds(delay);

        Vector3 targetPosition = position1 != null
            ? position1.position
            : object1 != null
                ? object1.transform.position
                : transform.position;

        if (object1 != null)
            object1.SetActive(false);

        if (object2 != null)
            object2.SetActive(true);

        if (object2 == null)
            yield break;

        Vector3 startPosition = object2.transform.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);

            object2.transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                eased);

            yield return null;
        }

        object2.transform.position = targetPosition;
    }
}
