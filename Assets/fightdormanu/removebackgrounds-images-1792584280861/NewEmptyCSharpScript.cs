
using UnityEngine;
using System.Collections;

public class ObjectMovement : MonoBehaviour
{
    public Transform position1;
    public Transform position2;
    public Transform position3;

    public float waitTime1 = 2f;
    public float waitTime2 = 3f;
    public float waitTime3 = 4f;

    public float moveSpeed = 2f;

    private Coroutine movementCoroutine;

    private void OnEnable()
    {
        // Reset to position 1 whenever enabled
        if (position1 != null)
        {
            transform.position = new Vector3(
                position1.position.x,
                position1.position.y,
                transform.position.z
            );
        }

        // Start the movement loop from the beginning
        movementCoroutine = StartCoroutine(StartMovementLoop());
    }

    private IEnumerator StartMovementLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitTime1);

            if (position1 != null)
                yield return MoveToPosition(position1.position);

            yield return new WaitForSeconds(waitTime2);

            if (position2 != null)
                yield return MoveToPosition(position2.position);

            yield return new WaitForSeconds(waitTime3);

            if (position3 != null)
                yield return MoveToPosition(position3.position);
        }
    }

    private IEnumerator MoveToPosition(Vector3 target)
    {
        Vector3 destination = new Vector3(
            target.x,
            target.y,
            transform.position.z
        );

        while (Vector3.Distance(transform.position, destination) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = destination;
    }

    private void OnDisable()
    {
        // Stop everything so the loop restarts fresh next time
        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
            movementCoroutine = null;
        }

        StopAllCoroutines();
    }
}
