using UnityEngine;

public class ObjectSwitcher : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;

    public float switchTime = 1f;

    private void Start()
    {
        object1.SetActive(true);
        object2.SetActive(false);

        InvokeRepeating(nameof(SwitchObjects), switchTime, switchTime);
    }

    private void SwitchObjects()
    {
        object1.SetActive(!object1.activeSelf);
        object2.SetActive(!object2.activeSelf);
    }
}