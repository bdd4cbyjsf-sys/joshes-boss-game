
using UnityEngine;

public class MoveBetweenPositions2D : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject prefabToSpawn;

    [Header("Positions")]
    public Transform position1;
    public Transform position2;
    public Transform position3;

    [Header("Movement")]
    public float speed = 3f;

    private GameObject spawnedObject;
    private Transform target;

    // ADDED: Remove cloned lightbeams when this object is enabled
    void OnEnable()
    {
        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
            spawnedObject = null;
        }
    }

    void Start()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogError("Please assign a prefab in the Inspector!");
            return;
        }

        // Create a clone of the prefab
        spawnedObject = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);

        // Start moving to Position 1
        target = position1;
    }

    void Update()
    {
        if (spawnedObject == null || target == null)
            return;

        spawnedObject.transform.position = Vector2.MoveTowards(
            spawnedObject.transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(spawnedObject.transform.position, target.position) < 0.01f)
        {
            if (target == position1)
                target = position2;
            else if (target == position2)
                target = position3;
            else
                target = position1;
        }
    }
}
