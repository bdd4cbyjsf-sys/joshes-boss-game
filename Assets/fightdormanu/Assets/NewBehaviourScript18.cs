using UnityEngine;

public class OppositeActivator : MonoBehaviour
{
    [Header("Object 1 and Object 2 will always be opposite states")]
    public GameObject object1;
    public GameObject object2;

    private void Update()
    {
        if (object1 == null || object2 == null)
            return;

        // If object1 is active, force object2 off
        if (object1.activeSelf)
        {
            if (object2.activeSelf)
                object2.SetActive(false);
        }
        else // If object1 is inactive, force object2 on
        {
            if (!object2.activeSelf)
                object2.SetActive(true);
        }
    }
}
