
using UnityEngine;
using System.Collections.Generic;

public class BossMovement : MonoBehaviour
{
    [Tooltip("Assign the points the boss should move between, in order.")]
    public List<Transform> waypoints;

    public float speed = 3f;

    [System.Serializable]
    public class SpeedOverride
    {
        [Tooltip("Drag the GameObject to monitor here.")]
        public GameObject targetObject;

        [Tooltip("Speed used while this object is active.")]
        public float speed = 3f;
    }

    [Header("Optional Speed Overrides")]
    public bool useSpeedOverrides = false;

    public List<SpeedOverride> speedOverrides = new List<SpeedOverride>()
    {
        new SpeedOverride(),
        new SpeedOverride(),
        new SpeedOverride(),
        new SpeedOverride()
    };

    private int currentIndex = 0;
    private bool movingForward = true;

    // Store the original position
    private Vector3 originalPosition;

    private void Awake()
    {
        originalPosition = transform.position;
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Count < 2)
            return;

        float currentSpeed = speed;

        if (useSpeedOverrides && speedOverrides != null)
        {
            foreach (SpeedOverride speedOverride in speedOverrides)
            {
                if (speedOverride != null &&
                    speedOverride.targetObject != null &&
                    speedOverride.targetObject.activeInHierarchy)
                {
                    currentSpeed = speedOverride.speed;
                }
            }
        }

        float step = currentSpeed * Time.deltaTime;
        Transform target = waypoints[currentIndex];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            step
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

    private void OnDisable()
    {
        // Return to the original position
        transform.position = originalPosition;

        // Reset movement so it starts from the beginning
        currentIndex = 0;
        movingForward = true;
    }
}
