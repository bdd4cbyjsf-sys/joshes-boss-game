
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomObjectEnabler2 : MonoBehaviour
{
    public GameObject[] objects;
    public float enableDuration = 0.9f;

    void Start()
    {
        StartCoroutine(EnableRandomObjects());
    }

    IEnumerator EnableRandomObjects()
    {
        while (true)
        {
            foreach (GameObject obj in objects)
            {
                if (obj != null)
                    obj.SetActive(false);
            }

            List<GameObject> shuffled = new List<GameObject>(objects);

            for (int i = 0; i < shuffled.Count; i++)
            {
                int randomIndex = Random.Range(i, shuffled.Count);

                GameObject temp = shuffled[i];
                shuffled[i] = shuffled[randomIndex];
                shuffled[randomIndex] = temp;
            }

            int count = Random.Range(1, shuffled.Count + 1);

            for (int i = 0; i < count; i++)
            {
                if (shuffled[i] != null)
                    shuffled[i].SetActive(true);
            }

            yield return new WaitForSeconds(enableDuration);
        }
    }
}
