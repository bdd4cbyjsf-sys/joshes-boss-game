using UnityEngine;

public class MoveLeftRight : MonoBehaviour
{
    public float speed = 2f;         // Movement speed
    public float switchInterval = 5f; // Time to switch direction

    private int direction = 1;       // 1 for right, -1 for left
    private float timer;

    void Start()
    {
        timer = switchInterval;
    }

    void Update()
    {
        // Move the object
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        // Count down the timer
        timer -= Time.deltaTime;

        // When timer runs out, switch direction and reset timer
        if (timer <= 0f)
        {
            direction *= -1;   // Flip direction
            timer = switchInterval;
        }
    }
}
