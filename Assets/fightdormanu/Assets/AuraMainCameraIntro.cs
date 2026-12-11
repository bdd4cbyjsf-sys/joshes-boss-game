using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AuraMainCameraIntro : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Player the camera follows after the intro finishes.")]
    public Transform player;

    [Tooltip("Optional point used as the cinematic target. If empty, Target Position is used.")]
    public Transform targetPoint;

    [Tooltip("Object enabled when the camera is halfway to the target.")]
    public GameObject objectToEnable;

    [Header("Target Position")]
    public Vector3 targetPosition;

    [Header("Timing")]
    public float startDelay = 1f;
    public float panDuration = 3f;
    public float slowApproachDuration = 2f;
    public float zoomInDuration = 4f;
    public float zoomOutDuration = 2f;
    public float postZoomDelay = 0.4f;
    public float returnDuration = 1.5f;

    [Header("Movement")]
    [Range(0.5f, 0.99f)]
    public float slowApproachStart = 0.85f;

    [Range(0f, 1f)]
    public float enableObjectAtProgress = 0.5f;

    [Header("Zoom")]
    [Tooltip("Orthographic size while zoomed in. Smaller values zoom closer.")]
    public float zoomInSize = 3f;

    [Header("Follow")]
    public bool followPlayerAfterIntro = true;
    public Vector3 followOffset = new Vector3(0f, 0f, -10f);
    public float followLerpSpeed = 5f;
    public float followZoomSize = 15f;
    public float followZoomSpeed = 5f;

    private Camera cam;
    private Vector3 originalPosition;
    private float originalZoom;
    private bool isOrthographic;
    private bool objectEnabled;
    private bool followEnabled;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        originalPosition = transform.position;
        isOrthographic = cam.orthographic;
        originalZoom = isOrthographic ? cam.orthographicSize : cam.fieldOfView;
    }

    private void Start()
    {
        StartCoroutine(IntroRoutine());
    }

    private IEnumerator IntroRoutine()
    {
        followEnabled = false;

        Vector3 target = targetPoint != null
            ? targetPoint.position
            : targetPosition;

        target.z = originalPosition.z;

        Vector3 nearTarget = Vector3.Lerp(
            originalPosition,
            target,
            slowApproachStart);

        float totalDistance = Vector3.Distance(originalPosition, target);

        yield return new WaitForSeconds(startDelay);

        if (totalDistance <= 0.001f)
        {
            if (objectToEnable != null)
                objectToEnable.SetActive(true);

            objectEnabled = true;
        }

        float elapsed = 0f;

        while (elapsed < panDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / panDuration);
            float eased = EaseInOutCubic(t);

            transform.position = Vector3.Lerp(
                originalPosition,
                nearTarget,
                eased);

            TryEnableObject(totalDistance);
            yield return null;
        }

        transform.position = nearTarget;

        elapsed = 0f;

        while (elapsed < slowApproachDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / slowApproachDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(
                nearTarget,
                target,
                eased);

            TryEnableObject(totalDistance);
            yield return null;
        }

        transform.position = target;

        yield return ZoomRoutine(originalZoom, zoomInSize, zoomInDuration);
        yield return ZoomRoutine(zoomInSize, originalZoom, zoomOutDuration);

        yield return new WaitForSeconds(postZoomDelay);

        elapsed = 0f;

        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / returnDuration);
            float eased = EaseInOutCubic(t);

            transform.position = Vector3.Lerp(
                target,
                originalPosition,
                eased);

            yield return null;
        }

        transform.position = originalPosition;

        followEnabled = followPlayerAfterIntro;
    }

    private IEnumerator ZoomRoutine(float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = Mathf.SmoothStep(0f, 1f, t);

            SetZoom(Mathf.Lerp(from, to, eased));
            yield return null;
        }

        SetZoom(to);
    }

    private void SetZoom(float value)
    {
        value = Mathf.Max(0.01f, value);

        if (isOrthographic)
            cam.orthographicSize = value;
        else
            cam.fieldOfView = value;
    }

    private void TryEnableObject(float totalDistance)
    {
        if (objectEnabled || objectToEnable == null || totalDistance <= 0.001f)
            return;

        float traveled = Vector3.Distance(
            originalPosition,
            transform.position);

        if (traveled / totalDistance >= enableObjectAtProgress)
        {
            objectToEnable.SetActive(true);
            objectEnabled = true;
        }
    }

    private void LateUpdate()
    {
        if (!followEnabled || player == null)
            return;

        Vector3 desired = player.position + followOffset;
        float blend = 1f - Mathf.Exp(-followLerpSpeed * Time.deltaTime);

        transform.position = Vector3.Lerp(
            transform.position,
            desired,
            blend);

        float currentZoom = isOrthographic
            ? cam.orthographicSize
            : cam.fieldOfView;

        float zoomBlend = 1f - Mathf.Exp(-followZoomSpeed * Time.deltaTime);

        SetZoom(Mathf.Lerp(currentZoom, followZoomSize, zoomBlend));
    }

    private static float EaseInOutCubic(float t)
    {
        return t < 0.5f
            ? 4f * t * t * t
            : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
    }
}
