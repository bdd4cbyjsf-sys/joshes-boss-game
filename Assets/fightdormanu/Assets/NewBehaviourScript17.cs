using UnityEngine;

public class PersistentObject : MonoBehaviour
{
    private static PersistentObject instance;

    private void Awake()
    {
        if (instance == null)
        {
            // This is the first instance, keep it
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Another instance already exists, destroy this one
            Destroy(gameObject);
        }
    }
}
