
using UnityEngine;

public class TeleportToOrigin : MonoBehaviour
{
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tele"))
        {
            transform.position = originalPosition;
        }
    }
}
