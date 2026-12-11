using UnityEngine;

public class ToggleObjects : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;

    private float timer1 = 0f;
    private float timer2 = 0f;

    private float interval1 = 0.2f;
    private float interval2 = 0.4f;

    void Update()
    {
        // Update both timers
        timer1 += Time.deltaTime;
        timer2 += Time.deltaTime;

        // Toggle Object 1 every 0.2 seconds
        if (timer1 >= interval1)
        {
            object1.SetActive(!object1.activeSelf);
            timer1 = 0f;
        }

        // Toggle Object 2 every 0.4 seconds
        if (timer2 >= interval2)
        {
            object2.SetActive(!object2.activeSelf);
            timer2 = 0f;
        }
    }
}
