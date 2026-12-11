
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomObjectToggler : MonoBehaviour
{
    [Header("Objects to Toggle")]
    [SerializeField] private List<GameObject> objectsToToggle = new List<GameObject>();

    [Header("Timing")]
    [SerializeField] private float startDelay = 2f;
    [SerializeField] private float randomEnableWindow = 7f;
    [SerializeField] private float minActiveTime = 0.7f;
    [SerializeField] private float maxActiveTime = 7.7f;

    private Coroutine mainCoroutine;

    private void OnEnable()
    {
        mainCoroutine = StartCoroutine(RunToggler());
    }

    private void OnDisable()
    {
        if (mainCoroutine != null)
        {
            StopCoroutine(mainCoroutine);
            mainCoroutine = null;
        }
    }

    private IEnumerator RunToggler()
    {
        // Wait before anything happens.
        yield return new WaitForSeconds(startDelay);

        // Start each object with a random delay,
        // so they activate independently within 7 seconds.
        foreach (GameObject obj in objectsToToggle)
        {
            if (obj == null)
                continue;

            StartCoroutine(ToggleObject(obj));
        }

        mainCoroutine = null;
    }

    private IEnumerator ToggleObject(GameObject obj)
    {
        while (true)
        {
            // Wait a random time before enabling.
            float enableDelay = Random.Range(0f, randomEnableWindow);
            yield return new WaitForSeconds(enableDelay);

            if (obj == null)
                yield break;

            // Enable the object.
            obj.SetActive(true);

            // Keep it enabled for a random duration.
            float activeTime = Random.Range(minActiveTime, maxActiveTime);
            yield return new WaitForSeconds(activeTime);

            if (obj == null)
                yield break;

            // Disable the object.
            obj.SetActive(false);
        }
    }
}
