
using System.Collections;
using UnityEngine;

public class MoveObject2D : MonoBehaviour
{
    public Transform object2;
    public float moveSpeed = 3f;
    public float returnTime = 3f;

    private Vector3 originalPosition;
    private Coroutine moveCoroutine;

    void Awake()
    {
        originalPosition = transform.position;
    }

    void OnEnable()
    {
        moveCoroutine = StartCoroutine(MoveSequence());
    }

    void OnDisable()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        transform.position = originalPosition;
    }

    IEnumerator MoveSequence()
    {
        // Wait 1 second before moving
        yield return new WaitForSeconds(1f);

        // Move to Object 2
        yield return StartCoroutine(MoveTo(object2.position));

        // Wait for the Inspector return time
        yield return new WaitForSeconds(returnTime);

        // Return to original position
        yield return StartCoroutine(MoveTo(originalPosition));

        moveCoroutine = null;
    }

    IEnumerator MoveTo(Vector3 targetPosition)
    {
        while (Vector2.Distance(transform.position, targetPosition) > 0.05f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;
    }
}
