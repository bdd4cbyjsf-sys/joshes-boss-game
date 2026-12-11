using UnityEngine;

public class RandomObjectActivator2 : MonoBehaviour
{
    [Header("Assign 3 Objects Here")]
    public GameObject[] objects = new GameObject[3];

    void Start()
    {
        ActivateRandomObject();
    }

    public void ActivateRandomObject()
    {
        // Disable all objects first
        foreach (GameObject obj in objects)
            obj.SetActive(false);

        // Pick one at random
        int randomIndex = Random.Range(0, objects.Length);

        // Enable it
        objects[randomIndex].SetActive(true);
    }
}
