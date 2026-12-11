using UnityEngine;
using System.Collections;

public class EnableScriptTemporarily : MonoBehaviour
{
    public MonoBehaviour targetScript;
    public GameObject targetObject;
    public float duration = 5f;

    private Coroutine activeCoroutine;

    private void OnEnable()
    {
        if (activeCoroutine != null)
            StopCoroutine(activeCoroutine);

        activeCoroutine = StartCoroutine(EnableForSeconds());
    }

    private IEnumerator EnableForSeconds()
    {
        if (targetScript != null)
            targetScript.enabled = true;

        if (targetObject != null)
            targetObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        if (targetScript != null)
            targetScript.enabled = false;

        if (targetObject != null)
            targetObject.SetActive(false);

        activeCoroutine = null;
    }
}