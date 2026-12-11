using System.Collections;
using UnityEngine;

public class RandomObjectActivator : MonoBehaviour
{
    [Tooltip("Assign the GameObjects to toggle")]
    public GameObject[] objects;

    private int currentActiveIndex = -1;

    private void Start()
    {
        // Disable all objects initially
        foreach (var obj in objects)
        {
            obj.SetActive(false);
        }

        // Start the coroutine
        StartCoroutine(ActivateObjectsRoutine());
    }

    private IEnumerator ActivateObjectsRoutine()
    {
        // Initial wait of 5 seconds
        yield return new WaitForSeconds(5f);

        while (true)
        {
            // Choose a random object index, different from current
            int newIndex = GetRandomIndexExcluding(currentActiveIndex);

            // Enable the chosen object
            objects[newIndex].SetActive(true);

            // Wait random seconds between 3 and 20
            float waitTime = Random.Range(3f, 20f);
            yield return new WaitForSeconds(waitTime);

            // Disable the currently active object
            objects[newIndex].SetActive(false);

            currentActiveIndex = newIndex;
        }
    }

    private int GetRandomIndexExcluding(int excludeIndex)
    {
        if (objects.Length == 0)
            return -1;

        if (objects.Length == 1)
            return 0;

        int index;
        do
        {
            index = Random.Range(0, objects.Length);
        } while (index == excludeIndex);

        return index;
    }
}
