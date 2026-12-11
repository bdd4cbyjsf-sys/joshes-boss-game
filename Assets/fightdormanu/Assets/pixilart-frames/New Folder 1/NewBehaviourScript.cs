using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RandomMove2D_XorDown : MonoBehaviour
{
    public float minSpeed = 2f;
    public float maxSpeed = 10f;
    public float directionChangeInterval = 4f; // seconds between changes

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private float moveSpeed;
    private float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ChooseNewDirectionAndSpeed();
        timer = directionChangeInterval;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            ChooseNewDirectionAndSpeed();
            timer = directionChangeInterval;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    void ChooseNewDirectionAndSpeed()
    {
        moveSpeed = Random.Range(minSpeed, maxSpeed);

        // Randomly choose between moving horizontally or vertically down
        bool moveHorizontal = (Random.value > 0.5f);

        if (moveHorizontal)
        {
            // Move either left (-1) or right (+1) randomly
            float directionX = (Random.value > 0.5f) ? 1f : -1f;
            moveDirection = new Vector2(directionX, 0f);
        }
        else
        {
            // Move straight down only
            moveDirection = Vector2.down;
        }
    }
}
