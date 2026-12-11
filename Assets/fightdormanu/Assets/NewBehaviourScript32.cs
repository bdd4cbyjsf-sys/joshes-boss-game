using UnityEngine;

public class ClickToDisable : MonoBehaviour
{
    void OnMouseDown()
    {
        // Disable this GameObject when clicked
        gameObject.SetActive(false);
    }
}
