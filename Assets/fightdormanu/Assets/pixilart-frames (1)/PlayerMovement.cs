
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private GameObject fieldObject;

    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Find FIELD automatically
        GameObject[] allObjects =
            Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.name == "FIELD" && obj.scene.IsValid())
            {
                fieldObject = obj;
                break;
            }
        }
    }

    private bool upPressedLastFrame;

    void Update()
    {
        // Horizontal movement (supports keyboard + Fire TV remote D-pad + mobile joystick)
        float moveInput = Input.GetAxisRaw("Horizontal");
        if (MobileJoystick.Enabled && Mathf.Abs(MobileJoystick.Horizontal) > 0.01f)
            moveInput = MobileJoystick.Horizontal;

        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );

        // Check nearby ground
        isGrounded = false;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            groundCheck.position,
            checkRadius,
            groundLayer
        );

        foreach (Collider2D hit in hits)
        {
            // Ignore FIELD and all its child objects
            if (fieldObject != null &&
                (hit.gameObject == fieldObject ||
                 hit.transform.IsChildOf(fieldObject.transform)))
            {
                continue;
            }

            // Found actual ground
            isGrounded = true;
            break;
        }

        // Jump: Space/W/Up Arrow or Fire TV remote D-pad Up (Vertical axis) or mobile joystick Up
        float vertical = Input.GetAxisRaw("Vertical");
        float joystickVertical = MobileJoystick.Enabled ? MobileJoystick.Vertical : 0f;
        bool upPressed = vertical > 0.5f || joystickVertical > 0.5f || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W);
        bool upJustPressed = upPressed && !upPressedLastFrame;
        upPressedLastFrame = upPressed;

        if ((Input.GetKeyDown(KeyCode.Space) || upJustPressed) && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }
    }
}
