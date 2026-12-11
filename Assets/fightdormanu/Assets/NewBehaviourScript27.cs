using UnityEngine;

public class CloneStateSync : MonoBehaviour
{
    public GameObject object3;   // Assign Object3 in the Inspector

    void Update()
    {
        SyncClones();
    }

    void SyncClones()
    {
        // Find all objects tagged "clone", active or inactive
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            // Must be in a scene (not a prefab)
            if (!obj.scene.isLoaded) continue;

            // Must have the clone tag
            if (obj.tag != "clone") continue;

            // Match clone active state to object3
            obj.SetActive(object3.activeSelf);
        }
    }
}
