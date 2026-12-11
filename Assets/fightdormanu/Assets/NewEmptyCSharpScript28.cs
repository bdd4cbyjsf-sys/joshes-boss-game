
using UnityEngine;
using System.Collections;

public class ObjectSpriteTimer : MonoBehaviour
{
    [Header("Objects")]
    public GameObject object2;
    public GameObject targetObject;

    [Header("Settings")]
    public float spriteDuration = 1.5f;

    private SpriteRenderer spriteRenderer;
    private bool isRunning = false;

    void Start()
    {
        spriteRenderer = targetObject.GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            spriteRenderer.enabled = false;
    }

    void Update()
    {
        if (!object2.activeInHierarchy && !isRunning)
        {
            StartCoroutine(SpriteTimer());
        }
    }

    IEnumerator SpriteTimer()
    {
        isRunning = true;

        spriteRenderer.enabled = true;

        yield return new WaitForSeconds(spriteDuration);

        spriteRenderer.enabled = false;

        isRunning = false;
    }
}
