using UnityEngine;

public class DisableOnEnable : MonoBehaviour
{
    public GameObject objectToDisable;
    public GameObject triggerObject;

    private void OnEnable()
    {
        CheckObjects();
    }

    private void Update()
    {
        CheckObjects();
    }

    private void CheckObjects()
    {
        if (objectToDisable == null)
        {
            return;
        }

        GameObject trigger = triggerObject != null ? triggerObject : gameObject;

        if (trigger.activeInHierarchy && objectToDisable.activeSelf)
        {
            objectToDisable.SetActive(false);
        }
    }
}
