
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomMultiObjectEnabler : MonoBehaviour
{
    [SerializeField] private List<GameObject> objectsToEnable = new List<GameObject>();

    [SerializeField] private int maxActiveObjects = 5;
    [SerializeField] private float checkInterval = 2f;
    [Range(0f, 1f)]
    [SerializeField] private float enableChance = 0.5f;

    private void Start()
    {
        foreach (GameObject obj in objectsToEnable)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        StartCoroutine(EnableRoutine());
    }

    private IEnumerator EnableRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(checkInterval);

            List<GameObject> inactiveObjects = objectsToEnable.FindAll(
                obj => obj != null && !obj.activeSelf
            );

            int activeCount = objectsToEnable.FindAll(
                obj => obj != null && obj.activeSelf
            ).Count;

            if (activeCount >= maxActiveObjects || inactiveObjects.Count == 0)
                continue;

            // 50/50 chance to enable one new object.
            if (Random.value < enableChance)
            {
                int index = Random.Range(0, inactiveObjects.Count);
                inactiveObjects[index].SetActive(true);
            }
        }
    }
}
