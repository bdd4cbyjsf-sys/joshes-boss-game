using UnityEngine;

public class SyncObjectsActiveState : MonoBehaviour
{
    [Tooltip("Object 1. If left empty, this GameObject is used.")]
    [SerializeField] private GameObject sourceObject;

    [Tooltip("Objects added here follow Object 1's enabled state.")]
    [SerializeField] private GameObject[] targetObjects;

    private void Reset()
    {
        sourceObject = gameObject;
    }

    private void OnEnable()
    {
        SyncTargets();
    }

    private void OnDisable()
    {
        SetTargetsActive(false);
    }

    private void Update()
    {
        SyncTargets();
    }

    private void SyncTargets()
    {
        GameObject source = sourceObject != null ? sourceObject : gameObject;
        SetTargetsActive(source.activeSelf);
    }

    private void SetTargetsActive(bool active)
    {
        if (targetObjects == null)
            return;

        for (int i = 0; i < targetObjects.Length; i++)
        {
            GameObject target = targetObjects[i];

            if (target != null && target.activeSelf != active)
                target.SetActive(active);
        }
    }
}
