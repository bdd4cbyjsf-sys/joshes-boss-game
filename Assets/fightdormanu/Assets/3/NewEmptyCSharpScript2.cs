
using UnityEngine;
using System.Collections;

public class objectmovement453 : MonoBehaviour
{
    [Header("Positions")]
    public Transform pos1;
    public Transform pos2;

    [Header("Object 2")]
    public GameObject object2;

    [Header("Settings")]
    public float moveSpeed = 3f;

    [Header("Player Control (optional)")]
    public bool playerControlled = false;
    public string horizontalAxis = "Horizontal";
    public string verticalAxis = "Vertical";
    public float waitTime = 6f;

    private Coroutine movementCoroutine;

    private void OnEnable()
    {
        // Make sure Object 2 is disabled
        if (object2 != null) object2.SetActive(false);

        // Start at position 1
        if (pos1 != null) transform.position = pos1.position;

        // Start the sequence only in scripted mode
        if (!playerControlled)
            movementCoroutine = StartCoroutine(MovementSequence());
    }

    private void Update()
    {
        if (!playerControlled) return;

        float moveX = Input.GetAxisRaw(horizontalAxis);
        float moveY = Input.GetAxisRaw(verticalAxis);
        if (MobileJoystick.Enabled)
        {
            if (Mathf.Abs(MobileJoystick.Horizontal) > 0.01f) moveX = MobileJoystick.Horizontal;
            if (Mathf.Abs(MobileJoystick.Vertical) > 0.01f) moveY = MobileJoystick.Vertical;
        }

        Vector3 move = new Vector3(moveX, moveY, 0f);
        if (move.sqrMagnitude > 1f) move.Normalize();
        transform.position += move * moveSpeed * Time.deltaTime;
    }

    private void OnDisable()
    {
        // Stop everything if this object gets disabled
        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
            movementCoroutine = null;
        }

        // Make sure Object 2 is disabled
        if (object2 != null)
            object2.SetActive(false);

        // Return to position 1
        if (pos1 != null)
            transform.position = pos1.position;
    }

    private IEnumerator MovementSequence()
    {
        // Move from position 1 to position 2
        yield return MoveToPosition(pos2.position);

        // Enable Object 2
        object2.SetActive(true);

        // Wait 6 seconds
        yield return new WaitForSeconds(waitTime);

        // Disable Object 2
        object2.SetActive(false);

        // Move back to position 1
        yield return MoveToPosition(pos1.position);

        movementCoroutine = null;
    }

    private IEnumerator MoveToPosition(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
    }
}
