using UnityEngine;

public class ToggleObjectsDelayed : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;

    private float timer = 0f;
    private bool lastState; // remembers last state of object1

    void Start()
    {
        // Record initial state of object1
        lastState = object1.activeSelf;
    }

    void Update()
    {
        bool currentState = object1.activeSelf;

        // If object1's state changed, reset timer
        if (currentState != lastState)
        {
            timer = 0f;
            lastState = currentState;
        }

        // Count up timer
        timer += Time.deltaTime;

        // After 9 seconds, toggle object2 based on object1's state
        if (timer >= 9f)
        {
            if (object1.activeSelf)
            {
                if (object2.activeSelf)
                    object2.SetActive(false);
            }
            else
            {
                if (!object2.activeSelf)
                    object2.SetActive(true);
            }
        }
    }
}
