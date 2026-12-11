
using UnityEngine;

public class DisableObject2 : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;

    void Update()
    {
        if (!object1.activeInHierarchy)
        {
            object2.SetActive(false);
        }
    }
}
