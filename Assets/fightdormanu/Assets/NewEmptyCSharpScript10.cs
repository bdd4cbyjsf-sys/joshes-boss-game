
using UnityEngine;

public class SwitchObjects : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;

    void Start()
    {
        Invoke(nameof(SwitchToObject2), 100f);
    }

    void SwitchToObject2()
    {
        object1.SetActive(false);
        object2.SetActive(true);
    }
}
