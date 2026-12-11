using UnityEngine;

public class ColliderControl : MonoBehaviour
{
    public GameObject object1; // Reference to Object 1
    public GameObject object2; // Reference to Object 2

    private BoxCollider2D object2Collider; // Reference to the BoxCollider2D on Object 2

    void Start()
    {
        // Get the BoxCollider2D component from Object 2
        object2Collider = object2.GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        // If Object 1 is active in the scene
        if (object1.activeSelf)
        {
            // Disable the BoxCollider2D of Object 2
            if (object2Collider != null && object2Collider.enabled)
            {
                object2Collider.enabled = false;
            }
        }
        else
        {
            // Enable the BoxCollider2D of Object 2 if Object 1 is not active
            if (object2Collider != null && !object2Collider.enabled)
            {
                object2Collider.enabled = true;
            }
        }
    }
}
