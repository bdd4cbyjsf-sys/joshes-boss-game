using UnityEngine;

public class SlowGrow : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Object to grow. Leave empty to grow this object.")]
    public Transform target;

    [Header("Growth")]
    [Tooltip("How much scale is added each second.")]
    public float growthPerSecond = 0.1f;

    [Tooltip("Maximum scale per axis. Set to 0 for no limit.")]
    public float maxScale = 0f;

    [Header("Axes")]
    public bool growX = true;
    public bool growY = true;

    [Header("Time")]
    [Tooltip("Keep growing while the game is paused.")]
    public bool useUnscaledTime = false;

    void Update()
    {
        Transform targetTransform = target != null ? target : transform;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        float delta = growthPerSecond * dt;

        Vector3 scale = targetTransform.localScale;

        if (growX)
            scale.x += delta;

        if (growY)
            scale.y += delta;

        if (maxScale > 0f)
        {
            scale.x = Mathf.Min(scale.x, maxScale);
            scale.y = Mathf.Min(scale.y, maxScale);
        }

        targetTransform.localScale = scale;
    }
}
