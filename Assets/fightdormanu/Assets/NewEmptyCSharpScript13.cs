
using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    public GameObject objectToDestroy;
    public float delay = 46f;

    void Start()
    {
        Destroy(objectToDestroy, delay);
    }
}
