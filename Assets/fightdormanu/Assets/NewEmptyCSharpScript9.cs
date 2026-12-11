
using UnityEngine;

public class AlternatingObjectPulse2D : MonoBehaviour
{
    [Header("Objects to Switch")]
    public GameObject object1;
    public GameObject object2;

    [Header("Switch Settings")]
    public float switchTime = 1f;

    private void Start()
    {
        if (object1 == null || object2 == null)
        {
            Debug.LogError("Please assign both objects in the Inspector!");
            enabled = false;
            return;
        }

        object1.SetActive(true);
        object2.SetActive(false);

        InvokeRepeating(nameof(SwitchObjects), switchTime, switchTime);
    }

    private void SwitchObjects()
    {
        object1.SetActive(!object1.activeSelf);
        object2.SetActive(!object2.activeSelf);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(SwitchObjects));
    }
}
