using UnityEngine;

public class LinkedDisable1 : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;
    public GameObject object3;
    public GameObject object4;

    void Update()
    {
        // If object1 is active, disable others
        if (object1.activeSelf)
        {
            DisableOthers(object1);
        }
        // If object2 is active, disable others
        else if (object2.activeSelf)
        {
            DisableOthers(object2);
        }
        // If object3 is active, disable others
        else if (object3.activeSelf)
        {
            DisableOthers(object3);
        }
        // If object4 is active, disable others
        else if (object4.activeSelf)
        {
            DisableOthers(object4);
        }
    }

    private void DisableOthers(GameObject activeObject)
    {
        if (object1 != activeObject) object1.SetActive(false);
        if (object2 != activeObject) object2.SetActive(false);
        if (object3 != activeObject) object3.SetActive(false);
        if (object4 != activeObject) object4.SetActive(false);
    }
}
