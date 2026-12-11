using UnityEngine;

public class CloneOriginal : MonoBehaviour
{
    public static GameObject original;

    void Awake()
    {
        // Store reference to the original object
        original = gameObject;
    }
}
