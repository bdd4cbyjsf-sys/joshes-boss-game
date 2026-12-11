using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RandomActivator : MonoBehaviour
{
    [Tooltip("List of GameObjects to enable/disable at random")]
    public List<GameObject> objects = new List<GameObject>();

    [Tooltip("Time interval (in seconds) between activations")]
    public float interval = 5f;

    [Header("Activation Settings")]
    [Tooltip("If checked, more than one object may be active at the same time.")]
    public bool allowMultipleActive = false;

    private void Start()
    {
        if (objects.Count == 0)
        {
            Debug.LogWarning("RandomActivator: No objects assigned!");
            return;
        }

        StartCoroutine(ActivateRandomObjectLoop());
    }

    private IEnumerator ActivateRandomObjectLoop()
    {
        while (true)
        {
            // If only one can be active, turn all off first
            if (!allowMultipleActive)
            {
                foreach (var obj in objects)
                {
                    if (obj != null) obj.SetActive(false);
                }
            }

            // Pick a random object
            GameObject chosen = objects[Random.Range(0, objects.Count)];

            // Enable it
            if (chosen != null)
                chosen.SetActive(true);

            // Wait for next activation
            yield return new WaitForSeconds(interval);

            // If only one can be active, disable it after the interval
            if (!allowMultipleActive)
            {
                if (chosen != null)
                    chosen.SetActive(false);
            }
        }
    }
}
