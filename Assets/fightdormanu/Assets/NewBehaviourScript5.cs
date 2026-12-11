using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomToggleController : MonoBehaviour
{
    [Header("Objects to toggle")]
    public List<GameObject> objects;

    [Header("Initial Settings")]
    public int initialActiveObjects = 1;

    [Header("Toggle Routine Settings")]
    public float normalToggleInterval = 18f;
    public int disableCountPerToggle = 2;
    public int enableCountPerToggle = 2;

    [Header("Fast Mode Settings (45% chance)")]
    public float fastModeCheckInterval = 12f;
    public float fastModeToggleInterval = 7f;
    public int fastModeActiveObjects = 3;
    public float fastModeDuration = 7f;

    [Header("Override Mode Settings (20% chance)")]
    public float overrideCheckInterval = 10f;
    public float overrideDuration = 4f;
    public int overrideActiveObjects = 4;

    [Header("Enable All Temporarily Settings")]
    public float enableAllMinWait = 5f;
    public float enableAllMaxWait = 20f;
    public float enableAllMinDuration = 4f;
    public float enableAllMaxDuration = 12f;

    private Coroutine toggleRoutine;
    private bool usingFastMode = false;
    private bool overrideActive = false;
    private bool allOverrideActive = false;

    private void Start()
    {
        // Enable initial active objects at start
        EnableRandomObjects(initialActiveObjects);

        // Start coroutines
        toggleRoutine = StartCoroutine(ToggleObjectsRoutine(normalToggleInterval));
        StartCoroutine(FortyFivePercentChanceRoutine());
        StartCoroutine(TwentyPercentChanceRoutine());
        StartCoroutine(EnableAllTemporarilyRoutine());
    }

    private IEnumerator ToggleObjectsRoutine(float interval)
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            if (!overrideActive && !allOverrideActive)
            {
                DisableRandomObjects(disableCountPerToggle);
                EnableRandomObjects(enableCountPerToggle);
            }
        }
    }

    private IEnumerator FortyFivePercentChanceRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(fastModeCheckInterval);

            float chance = Random.value;
            if (chance <= 0.45f && !usingFastMode && !overrideActive && !allOverrideActive)
            {
                usingFastMode = true;

                if (toggleRoutine != null)
                    StopCoroutine(toggleRoutine);

                SetExactlyNActiveObjects(fastModeActiveObjects);

                toggleRoutine = StartCoroutine(ToggleObjectsRoutine(fastModeToggleInterval));

                yield return new WaitForSeconds(fastModeDuration);

                if (toggleRoutine != null)
                    StopCoroutine(toggleRoutine);

                toggleRoutine = StartCoroutine(ToggleObjectsRoutine(normalToggleInterval));
                usingFastMode = false;
            }
        }
    }

    private IEnumerator TwentyPercentChanceRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(overrideCheckInterval);

            float chance = Random.value;
            if (chance <= 0.20f && !overrideActive && !allOverrideActive)
            {
                overrideActive = true;

                List<bool> prevStates = new List<bool>();
                foreach (var obj in objects)
                    prevStates.Add(obj.activeSelf);

                SetExactlyNActiveObjects(overrideActiveObjects);

                yield return new WaitForSeconds(overrideDuration);

                for (int i = 0; i < objects.Count; i++)
                    objects[i].SetActive(prevStates[i]);

                overrideActive = false;
            }
        }
    }

    private IEnumerator EnableAllTemporarilyRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(enableAllMinWait, enableAllMaxWait);
            yield return new WaitForSeconds(waitTime);

            float activeTime = Random.Range(enableAllMinDuration, enableAllMaxDuration);

            if (!allOverrideActive && !overrideActive)
            {
                allOverrideActive = true;

                List<bool> prevStates = new List<bool>();
                foreach (var obj in objects)
                    prevStates.Add(obj.activeSelf);

                foreach (var obj in objects)
                    obj.SetActive(true);

                yield return new WaitForSeconds(activeTime);

                for (int i = 0; i < objects.Count; i++)
                    objects[i].SetActive(prevStates[i]);

                allOverrideActive = false;
            }
        }
    }

    // Helper functions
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
        foreach (var obj in objects)
            obj.SetActive(false);

        EnableRandomObjects(count);
    }
}
