using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Simple2DMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Get input for horizontal and vertical axes (WASD + Arrow keys + Fire TV D-pad + mobile joystick)
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        float moveY = Input.GetAxisRaw("Vertical");   // W/S or Up/Down / D-pad
        if (MobileJoystick.Enabled)
        {
            if (Mathf.Abs(MobileJoystick.Horizontal) > 0.01f) moveX = MobileJoystick.Horizontal;
            if (Mathf.Abs(MobileJoystick.Vertical) > 0.01f) moveY = MobileJoystick.Vertical;
        }

        movement = new Vector2(moveX, moveY);
        if (movement.sqrMagnitude > 1f) movement.Normalize();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
    }
}
