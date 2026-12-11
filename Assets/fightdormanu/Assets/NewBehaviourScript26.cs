using UnityEngine;

public class DisableOnTouchExceptPlayer : MonoBehaviour
{
    [Header("Tags that should NOT be disabled")]
    public string playerTag = "Player";
    public string fieldTag = "FIELD";   // ← NEW

    private void HandleObject(Collider2D other)
    {
        // Ignore objects with immune tags
        if (other.CompareTag(playerTag) || other.CompareTag(fieldTag))
            return;

        // Stop physics so it can't slide into the player
        Rigidbody2D rb = other.attachedRigidbody;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        // Disable
        other.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleObject(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        HandleObject(other);
    }
}
