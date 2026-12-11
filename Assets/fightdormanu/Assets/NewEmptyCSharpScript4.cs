
using UnityEngine;

public class RemoveOnDisable : MonoBehaviour
{
    private int disableCount = 0;

    private void Awake()
    {
        // Disable the object at the start of the game
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        disableCount++;

        // Destroy the object on the second disable
        if (disableCount >= 2)
        {
            Destroy(gameObject);
        }
    }
}
