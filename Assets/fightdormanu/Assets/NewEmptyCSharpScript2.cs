
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomObjectEnabler : MonoBehaviour
{
    [Header("Objects to Randomly Enable")]
    [SerializeField] private List<GameObject> objectsToEnable = new List<GameObject>();

    [Header("Settings")]
    [SerializeField] private float enableDuration = 12f;
    [SerializeField] private float firstEnableDelay = 5f;
    [SerializeField] private float nextEnableDelay = 3f;

    private Coroutine routine;

    private void OnEnable()
    {
        ResetObjects();
        routine = StartCoroutine(RandomEnableRoutine());
    }

    private void OnDisable()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        ResetObjects();
    }

    private void ResetObjects()
    {
        foreach (GameObject obj in objectsToEnable)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    private IEnumerator RandomEnableRoutine()
    {
        // Wait 5 seconds before the first enable.
        yield return new WaitForSeconds(firstEnableDelay);

        while (true)
        {
            List<GameObject> availableObjects = objectsToEnable.FindAll(
                obj => obj != null
            );

            if (availableObjects.Count == 0)
            {
                yield return null;
                continue;
            }

            // Pick a random object.
            int randomIndex = Random.Range(0, availableObjects.Count);
            GameObject selectedObject = availableObjects[randomIndex];

            // Enable the selected object.
            selectedObject.SetActive(true);

            // Keep it enabled for 12 seconds.
            yield return new WaitForSeconds(enableDuration);

            // Disable it.
            selectedObject.SetActive(false);

            // Wait 3 seconds before enabling the next object.
            yield return new WaitForSeconds(nextEnableDelay);
        }
    }
}
