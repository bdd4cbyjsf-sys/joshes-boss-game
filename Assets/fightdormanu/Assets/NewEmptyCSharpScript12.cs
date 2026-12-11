
using UnityEngine;

public class ObjectStateSwitcher : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;
    public GameObject object3;

    void Update()
    {
        if (object1 == null || object2 == null || object3 == null)
            return;

        if (!object1.activeSelf)
        {
            object2.SetActive(false);
            object3.SetActive(true);
        }
        else
        {
            object2.SetActive(true);
            object3.SetActive(false);
        }
    }
}
