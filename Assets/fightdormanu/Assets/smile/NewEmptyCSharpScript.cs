
using UnityEngine;

public class SpecialBarrierTeleport : MonoBehaviour
{
    public Transform teleportPoint;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Specialbarrier"))
        {
            transform.position = teleportPoint.position;
        }
    }
}
