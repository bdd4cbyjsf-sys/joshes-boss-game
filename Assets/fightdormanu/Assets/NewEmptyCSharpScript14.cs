
using System.Collections;
using UnityEngine;

public class DelayedObjectEnable : MonoBehaviour
{
    [Header("Object to Control")]
    [SerializeField] private GameObject targetObject;

    [Header("Settings")]
    [SerializeField] private float delaySeconds = 20f;

    private bool canBeEnabled = false;

    private void Awake()
    {
        if (targetObject == null)
        {
            targetObject = gameObject;
        }

        targetObject.SetActive(false);
        StartCoroutine(EnableAfterDelay());
    }

    private IEnumerator EnableAfterDelay()
    {
        yield return new WaitForSeconds(delaySeconds);

        canBeEnabled = true;
        targetObject.SetActive(true);
    }

    private void LateUpdate()
    {
        if (!canBeEnabled && targetObject != null && targetObject.activeSelf)
        {
            targetObject.SetActive(false);
        }
    }
}
