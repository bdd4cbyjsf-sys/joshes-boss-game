using UnityEngine;

public class ReEnableAfterDelay : MonoBehaviour
{
    [Tooltip("The object to monitor and re-enable.")]
    public GameObject targetObject;

    public float delay = 3.8f;
    private bool waiting = false;

    void Update()
    {
        // If the object is disabled and we are not already waiting
        if (targetObject != null && !targetObject.activeSelf && !waiting)
        {
            StartCoroutine(EnableAfterDelay());
        }
    }

    private System.Collections.IEnumerator EnableAfterDelay()
    {
        waiting = true;
        yield return new WaitForSeconds(delay);
        targetObject.SetActive(true);
        waiting = false;
    }
}
