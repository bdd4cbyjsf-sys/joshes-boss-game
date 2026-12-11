using UnityEngine;

public class enabledisableenable334 : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;

    private void Update()
    {
        if (object1 == null || object2 == null)
        {
            return;
        }

        object1.SetActive(object2.activeSelf);
    }
}
