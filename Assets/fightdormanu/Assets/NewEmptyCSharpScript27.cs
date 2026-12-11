
using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    public Transform PositionObject;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.attachedRigidbody;

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = PositionObject.position;
            }
            else
            {
                other.transform.position = PositionObject.position;
            }
        }
    }
}
