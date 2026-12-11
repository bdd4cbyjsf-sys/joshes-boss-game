using UnityEngine;

public class EnableObjectOnDisable : MonoBehaviour
{
    [Header("Objects")]
    [Tooltip("Object that is watched for being disabled.")]
    public GameObject object1;

    [Tooltip("Object enabled when Object 1 is disabled.")]
    public GameObject object2;

    private bool wasActive;

    private void Awake()
    {
        if (object1 == null)
            object1 = gameObject;
    }

    private void Start()
    {
        wasActive = object1 != null && object1.activeInHierarchy;
    }

    private void OnDisable()
    {
        if (object1 == gameObject && object2 != null)
            object2.SetActive(true);
    }

    private void Update()
    {
        if (object1 == null || object2 == null || object1 == gameObject)
            return;

        bool isActive = object1.activeInHierarchy;

        if (wasActive && !isActive)
            object2.SetActive(true);

        wasActive = isActive;
    }
}
