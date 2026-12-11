using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomToggleFromSingleList : MonoBehaviour
{
    public List<GameObject> objects;  // All objects that can be enabled/disabled

    private Coroutine toggleRoutine;
    private bool usingFastMode = false;
    private bool overrideActive = false;

    private void Start()
    {
        EnableRandomObjects(1); // Start with one random object enabled

        toggleRoutine = StartCoroutine(ToggleObjectsRoutine(18f));  // Normal toggle
        StartCoroutine(RandomChanceRoutine());  // 45% every 12s
        StartCoroutine(OverrideFourObjectRoutine()); // 20% every 10s
    }

    private IEnumerator ToggleObjectsRoutine(float interval)
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            if (!overrideActive)  // Skip toggle if 4-second override is active
            {
                DisableRandomObjects(2);
                EnableRandomObjects(2);
            }
        }
    }

    private IEnumerator RandomChanceRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(12f);

            float chance = Random.value;
            if (chance <= 0.45f && !usingFastMode && !overrideActive)
            {
                usingFastMode = true;

                if (toggleRoutine != null)
                    StopCoroutine(toggleRoutine);

                SetExactlyNActiveObjects(3);

                toggleRoutine = StartCoroutine(ToggleObjectsRoutine(7f));

                yield return new WaitForSeconds(7f);

                if (toggleRoutine != null)
                    StopCoroutine(toggleRoutine);

                toggleRoutine = StartCoroutine(ToggleObjectsRoutine(18f));
                usingFastMode = false;
            }
        }
    }

    private IEnumerator OverrideFourObjectRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(10f);

            float chance = Random.value;
            if (chance <= 0.20f && !overrideActive)
            {
                overrideActive = true;

                // Store current state
                List<bool> previousStates = new List<bool>();
                foreach (var obj in objects)
                {
                    previousStates.Add(obj.activeSelf);
                }

                // Set exactly 4 active
                SetExactlyNActiveObjects(4);

                yield return new WaitForSeconds(4f);

                // Restore previous state
                for (int i = 0; i < objects.Count; i++)
                {
                    objects[i].SetActive(previousStates[i]);
                }

                overrideActive = false;
            }
        }
    }

    private void DisableRandomObjects(int count)
    {
        List<GameObject> activeObjects = objects.FindAll(obj => obj.activeSelf);

        for (int i = 0; i < count && activeObjects.Count > 0; i++)
        {
            int index = Random.Range(0, activeObjects.Count);
            activeObjects[index].SetActive(false);
            activeObjects.RemoveAt(index);
        }
    }

    private void EnableRandomObjects(int count)
    {
        List<GameObject> inactiveObjects = objects.FindAll(obj => !obj.activeSelf);

        for (int i = 0; i < count && inactiveObjects.Count > 0; i++)
        {
            int index = Random.Range(0, inactiveObjects.Count);
            inactiveObjects[index].SetActive(true);
            inactiveObjects.RemoveAt(index);
        }
    }

    private void SetExactlyNActiveObjects(int count)
    {
        foreach (GameObject obj in objects)
        {
            obj.SetActive(false);
        }

        EnableRandomObjects(count);
    }
}
