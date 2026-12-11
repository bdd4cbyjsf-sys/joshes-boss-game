
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossMovement3 : MonoBehaviour
{
    [Header("Waypoints")]
    [Tooltip("Assign the points the boss should move between, in order.")]
    public List<Transform> waypoints;

    [Header("Movement Speed")]
    [Min(0f)]
    public float speed = 3f;

    [Tooltip("Speed multiplier during the mini boost.")]
    [Min(1f)]
    public float miniBoostMultiplier = 1.5f;

    [Tooltip("Speed multiplier during the full boost.")]
    [Min(1f)]
    public float fullBoostMultiplier = 3f;

    [Tooltip("Speed during the mega boost.")]
    [Min(0f)]
    public float megaBoostSpeed = 40f;

    private float normalSpeed;
    private int currentIndex = 0;
    private bool movingForward = true;

    [Header("Speed Burst Timing")]
    public Vector2 burstWaitRange = new Vector2(10f, 40f);
    public float initialDuration = 4f;
    public float miniBoostDuration = 4f;
    public float fullBoostDuration = 8f;

    [Header("Mega Boost Timing")]
    public Vector2 megaBoostWaitRange = new Vector2(70f, 90f);
    public float megaBoostDuration = 6f;

    void Start()
    {
        normalSpeed = speed;
        StartCoroutine(SpeedBurstRoutine());
        StartCoroutine(MegaBoostRoutine());
    }

    void Update()
    {
        if (waypoints == null || waypoints.Count < 2)
            return;

        float step = speed * Time.deltaTime;
        Transform target = waypoints[currentIndex];

        transform.position = Vector3.MoveTowards(
            transform.position, target.position, step
        );

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            if (movingForward)
            {
                currentIndex++;

                if (currentIndex >= waypoints.Count)
                {
                    currentIndex = waypoints.Count - 2;
                    movingForward = false;
                }
            }
            else
            {
                currentIndex--;

                if (currentIndex < 0)
                {
                    currentIndex = 1;
                    movingForward = true;
                }
            }
        }
    }

    IEnumerator SpeedBurstRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(
                burstWaitRange.x, burstWaitRange.y
            );
            yield return new WaitForSeconds(waitTime);

            // Initial phase: normal speed
            speed = normalSpeed;
            yield return new WaitForSeconds(initialDuration);

            // Mini boost
            speed = normalSpeed * miniBoostMultiplier;
            yield return new WaitForSeconds(miniBoostDuration);

            // Full boost
            speed = normalSpeed * fullBoostMultiplier;
            yield return new WaitForSeconds(fullBoostDuration);

            // Return to normal speed
            speed = normalSpeed;
        }
    }

    IEnumerator MegaBoostRoutine()
    {
        float waitTime = Random.Range(
            megaBoostWaitRange.x, megaBoostWaitRange.y
        );
        yield return new WaitForSeconds(waitTime);

        float previousSpeed = speed;
        speed = megaBoostSpeed;

        yield return new WaitForSeconds(megaBoostDuration);

        speed = previousSpeed;
    }
}
