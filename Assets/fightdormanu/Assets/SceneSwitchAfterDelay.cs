using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitchAfterDelay : MonoBehaviour
{
    [Tooltip("Name of the scene to load")]
    public string sceneToLoad;

    [Tooltip("Seconds to wait before switching scenes")]
    public float delay = 4f;

    private void Start()
    {
        StartCoroutine(SwitchScene());
    }

    private IEnumerator SwitchScene()
    {
        yield return new WaitForSeconds(delay);

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("SceneSwitchAfterDelay: No scene name set.");
            yield break;
        }

        SceneManager.LoadScene(sceneToLoad);
    }
}
