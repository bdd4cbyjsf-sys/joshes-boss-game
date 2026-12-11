using UnityEngine;
using System.Collections;

public class EnableScriptRandomly : MonoBehaviour
{
    [Tooltip("The script (component) to enable")]
    public MonoBehaviour scriptToEnable;

    public float minDelay = 20f;
    public float maxDelay = 30f;

    void Start()
    {
        if (scriptToEnable != null)
        {
            scriptToEnable.enabled = false; // Start disabled
            StartCoroutine(EnableAfterRandomDelay());
        }
        else
        {
            Debug.LogWarning("No script assigned to enable.");
        }
    }

    IEnumerator EnableAfterRandomDelay()
    {
        float delay = Random.Range(minDelay, maxDelay);
        yield return new WaitForSeconds(delay);
        scriptToEnable.enabled = true;
        Debug.Log($"Enabled {scriptToEnable.GetType().Name} after {delay} seconds");
    }
}
