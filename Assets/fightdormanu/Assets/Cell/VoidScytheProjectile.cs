
using UnityEngine;

public class VoidScytheProjectile : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Orbit Settings")]
    public float orbitRadius = 3.5f;
    public float orbitSpeed = 180f;

    [Header("Blade Rotation")]
    public float spinSpeed = 720f;

    [Header("Movement")]
    public float approachSpeed = 8f;

    private float currentAngle;
    private bool orbiting;

    // Fixed position where the orbit started
    private Vector2 lockedCentre;

    public void Launch(
        Vector2 launchDirection,
        float launchSpeed,
        float launchCurveSpeed,
        float launchCurveDirection,
        float launchLifetime)
    {
        rb = GetComponent<Rigidbody2D>();

        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (player == null)
        {
            Debug.LogError("No Player tagged Player found!");
            Destroy(gameObject);
            return;
        }

        // Remember the player's position ONCE
        lockedCentre = player.position;

        orbitRadius = 3.5f;
        orbitSpeed = 180f;
        spinSpeed = 720f;
        approachSpeed = launchSpeed;

        currentAngle = Mathf.Atan2(
            transform.position.y - lockedCentre.y,
            transform.position.x - lockedCentre.x
        ) * Mathf.Rad2Deg;

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }

        Destroy(gameObject, launchLifetime);

        orbiting = true;
    }

    private void FixedUpdate()
    {
        if (!orbiting)
            return;

        // Orbit around the ORIGINAL position
        currentAngle += orbitSpeed * Time.fixedDeltaTime;

        float radians = currentAngle * Mathf.Deg2Rad;

        Vector2 offset = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ) * orbitRadius;

        Vector2 targetPosition = lockedCentre + offset;

        Vector2 currentPosition = rb != null
            ? rb.position
            : (Vector2)transform.position;

        Vector2 newPosition = Vector2.MoveTowards(
            currentPosition,
            targetPosition,
            approachSpeed * Time.fixedDeltaTime
        );

        if (rb != null)
            rb.MovePosition(newPosition);
        else
            transform.position = newPosition;

        transform.Rotate(
            0f,
            0f,
            spinSpeed * Time.fixedDeltaTime
        );
    }
}
