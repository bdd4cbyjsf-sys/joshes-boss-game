using UnityEngine;

public class PupilFollow : MonoBehaviour
{
    [Header("Target to look at")]
    public Transform player;

    [Header("Eye settings")]
    public Transform eyeCenter;        // center of the eye
    public float maxDistance = 0.1f;   // max distance pupil can move from center
    public float minPlayerDistance = 0.2f; // distance threshold to reset pupil
    public float smoothSpeed = 10f;    // how fast pupil moves

    private Vector3 initialLocalPos;

    void Start()
    {
        initialLocalPos = transform.localPosition;
    }

    void Update()
    {
        if (player == null) return;

        // direction to player in world space
        Vector3 worldDir = player.position - eyeCenter.position;

        // distance from player
        float dist = worldDir.magnitude;

        Vector3 targetLocalPos;

        if (dist < minPlayerDistance)
        {
            // player too close → return to original
            targetLocalPos = initialLocalPos;
        }
        else
        {
            // clamp to max distance
            if (worldDir.magnitude > maxDistance)
                worldDir = worldDir.normalized * maxDistance;

            // convert to local space
            Vector3 localDir = eyeCenter.InverseTransformDirection(worldDir);

            targetLocalPos = initialLocalPos + localDir;
        }

        // smoothly move pupil
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetLocalPos, Time.deltaTime * smoothSpeed);
    }
}
