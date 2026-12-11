using UnityEngine;

public class LinkedDisable : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;
    public GameObject object3;
    public GameObject object4;

    private bool lastState;

    void Start()
    {
        // Remember the initial state of object1
        lastState = object1.activeSelf;

        // Sync the others to start in the same state
        SetLinkedObjectsActive(lastState);
    }

    void Update()
    {
        // Only act if object1's active state has changed
        if (object1.activeSelf != lastState)
        {
            lastState = object1.activeSelf;
            SetLinkedObjectsActive(lastState);
        }
    }

    private void SetLinkedObjectsActive(bool state)
    {
        if (object2.activeSelf != state) object2.SetActive(state);
        if (object3.activeSelf != state) object3.SetActive(state);
        if (object4.activeSelf != state) object4.SetActive(state);
    }
}

