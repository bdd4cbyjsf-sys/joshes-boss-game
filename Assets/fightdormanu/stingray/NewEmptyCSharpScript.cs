
using UnityEngine;
using System.Collections;

public class randomenable33 : MonoBehaviour
{
    [Header("Object")]
    [SerializeField] private GameObject objectToEnable;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float audioPitch = 1f;

    [Header("Warning Glow")]
    [SerializeField] private SpriteRenderer glowRenderer;
    [SerializeField] private Color warningColor = Color.red;

    private Color originalColor;

    [Header("Timing")]
    [SerializeField] private float minInterval = 12f;
    [SerializeField] private float maxInterval = 33f;
    [SerializeField] private float enableDuration = 7f;
    [SerializeField] private float audioLeadTime = 1f;

    private Coroutine routine;

    private void Awake()
    {
        if (glowRenderer != null)
            originalColor = glowRenderer.color;
    }

    private void OnEnable()
    {
        ResetVisuals();

        routine = StartCoroutine(RandomEnableRoutine());
    }

    private void OnDisable()
    {
        // Stop everything and reset visuals
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        ResetVisuals();

        // Disable target object
        if (objectToEnable != null)
            objectToEnable.SetActive(false);

        // Stop warning audio
        if (audioSource != null)
            audioSource.Stop();
    }

    private void ResetVisuals()
    {
        if (glowRenderer != null)
            glowRenderer.color = originalColor;
    }

    private IEnumerator RandomEnableRoutine()
    {
        while (true)
        {
            float randomWait = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(randomWait);

            // Turn red
            if (glowRenderer != null)
                glowRenderer.color = warningColor;

            // Play warning sound
            if (audioSource != null)
            {
                audioSource.pitch = audioPitch;
                audioSource.Play();
            }

            yield return new WaitForSeconds(audioLeadTime);

            // Restore original colour
            ResetVisuals();

            // Enable target object
            if (objectToEnable != null)
                objectToEnable.SetActive(true);

            yield return new WaitForSeconds(enableDuration);

            // Disable target object
            if (objectToEnable != null)
                objectToEnable.SetActive(false);
        }
    }
}
