
using UnityEngine;
using System.Collections;

public class RandomSpawner2D : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject prefab;
    public int maximumClones = 11;
    public float spawnInterval = 1f;
    public float cameraPadding = 0.5f;

    [Header("Object to Enable")]
    public GameObject secondObject;
    public float enableDuration = 3f;

    [Header("Warning")]
    public GameObject warningPrefab;
    public float warningDuration = 1f;
    public float warningFlashInterval = 0.5f;

    private Camera mainCamera;
    private Coroutine spawnCoroutine;

    private void OnEnable()
    {
        if (prefab != null)
            prefab.SetActive(true);

        if (secondObject != null)
            secondObject.SetActive(false);

        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError(
                "No Main Camera found! Tag your camera MainCamera."
            );
            return;
        }

        spawnCoroutine = StartCoroutine(SpawnClones());
    }

    private void OnDisable()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnClones()
    {
        for (int i = 0; i < maximumClones; i++)
        {
            Vector3 randomPosition = GetRandomCameraPosition();

            if (warningPrefab != null)
            {
                GameObject warning = Instantiate(
                    warningPrefab,
                    randomPosition,
                    Quaternion.identity
                );

                warning.SetActive(true);

                yield return FlashWarning(warning);

                Destroy(warning);
            }

            GameObject clone = Instantiate(
                prefab,
                randomPosition,
                Quaternion.identity
            );

            // Make sure the spawned clone is enabled
            clone.SetActive(true);

            TouchObject2D touch =
                clone.GetComponent<TouchObject2D>();

            if (touch == null)
                touch = clone.AddComponent<TouchObject2D>();

            touch.secondObject = secondObject;
            touch.enableDuration = enableDuration;

            // Wait before spawning the next clone
            yield return new WaitForSeconds(spawnInterval);
        }

        spawnCoroutine = null;
    }

    private IEnumerator FlashWarning(GameObject warning)
    {
        float elapsed = 0f;
        bool visible = true;
        float interval = Mathf.Max(0.05f, warningFlashInterval);
        float duration = Mathf.Max(0f, warningDuration);

        while (elapsed < duration)
        {
            if (warning == null)
                yield break;

            warning.SetActive(visible);
            visible = !visible;

            float step = Mathf.Min(interval, duration - elapsed);
            yield return new WaitForSeconds(step);
            elapsed += step;
        }
    }

    private Vector3 GetRandomCameraPosition()
    {
        float distance = Mathf.Abs(mainCamera.transform.position.z);

        Vector3 bottomLeft = mainCamera.ViewportToWorldPoint(
            new Vector3(0f, 0f, distance)
        );

        Vector3 topRight = mainCamera.ViewportToWorldPoint(
            new Vector3(1f, 1f, distance)
        );

        float minX = bottomLeft.x + cameraPadding;
        float maxX = topRight.x - cameraPadding;
        float minY = bottomLeft.y + cameraPadding;
        float maxY = topRight.y - cameraPadding;

        return new Vector3(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY),
            0f
        );
    }
}

public class TouchObject2D : MonoBehaviour
{
    public GameObject secondObject;
    public float enableDuration = 3f;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player"))
            return;

        activated = true;

        if (secondObject != null)
        {
            secondObject.SetActive(true);
            StartCoroutine(DisableAfterTime());
        }
    }

    private IEnumerator DisableAfterTime()
    {
        yield return new WaitForSeconds(enableDuration);

        if (secondObject != null)
            secondObject.SetActive(false);
    }
}
