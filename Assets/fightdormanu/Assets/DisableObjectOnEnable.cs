using UnityEngine;

public class DestroyObjectOnEnable : MonoBehaviour
{
    [Header("Objects")]
    [Tooltip("Object that is watched for being enabled.")]
    public GameObject object1;

    [Tooltip("Object destroyed when Object 1 is enabled.")]
    public GameObject object2;

    private bool wasActive;
    private bool initialized;

    private void Awake()
    {
        if (object1 == null)
            object1 = gameObject;
    }

    private void Start()
    {
        wasActive = object1 != null && object1.activeInHierarchy;
        initialized = true;
    }

    private void OnEnable()
    {
        if (!initialized)
            return;

        if (object1 == gameObject && object2 != null)
            Destroy(object2);
    }

    private void Update()
    {
        if (object1 == null || object2 == null || object1 == gameObject)
            return;

        bool isActive = object1.activeInHierarchy;

        if (!wasActive && isActive)
            Destroy(object2);

        wasActive = isActive;
    }
}