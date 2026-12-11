
using UnityEngine;

public class RandomObjectEnable3 : MonoBehaviour
{
    public GameObject[] objects = new GameObject[3];

    void Start()
    {
        // Disable all objects
        foreach (GameObject obj in objects)
        {
            obj.SetActive(false);
        }

        // Pick one object at random
        int randomIndex = Random.Range(0, objects.Length);

        // Enable only the selected object
        objects[randomIndex].SetActive(true);
    }
}
