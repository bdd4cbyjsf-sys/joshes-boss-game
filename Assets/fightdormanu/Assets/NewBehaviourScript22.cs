using UnityEngine;

public class EnableScriptAfterDelay : MonoBehaviour
{
    [Header("Target settings")]
    public MonoBehaviour scriptToEnable;  // The script you want to enable
    public GameObject objectToDisable;    // The object you want to disable

    [Header("Delay settings")]
    public float delay = 10f; // Time in seconds before enabling/disabling

    private void Start()
    {
        // Start the coroutine that waits then performs the actions
        StartCoroutine(EnableAndDisableAfterDelay());
    }

    private System.Collections.IEnumerator EnableAndDisableAfterDelay()
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delay);

        // Enable the target script
        if (scriptToEnable != null)
            scriptToEnable.enabled = true;

        // Disable the target object
        if (objectToDisable != null)
            objectToDisable.SetActive(false);
    }
}
