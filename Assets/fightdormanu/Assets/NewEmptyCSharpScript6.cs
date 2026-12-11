using UnityEngine;

public class ObjectEnabler : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;

    void Update()
    {
        object2.SetActive(object1.activeSelf);
    }
}