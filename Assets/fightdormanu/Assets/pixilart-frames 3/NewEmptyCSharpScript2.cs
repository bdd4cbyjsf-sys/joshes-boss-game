using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public float speed = 5f;
    public float distance = 2f;

    private static FollowPlayer originalInstance;

    void Awake()
    {
        if (originalInstance == null)
        {
            originalInstance = this;
        }
        else if (originalInstance != this)
        {
            Destroy(gameObject, 10f);
        }
    }

    void Update()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position
            - player.forward * distance;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );
    }
}