
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Button))]
public class UIButtonSceneSwitcher : MonoBehaviour
{
    [Tooltip("Name of the scene to load")]
    public string sceneName;

    [Header("Scene Load Delay")]
    public bool addDelay = false;

    [Tooltip("Delay in seconds before loading the scene")]
    public float delayValue = 3f;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        btn.onClick.AddListener(SwitchScene);
    }

    private void SwitchScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            if (addDelay)
            {
                StartCoroutine(LoadSceneWithDelay());
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }
        }
        else
        {
            Debug.LogWarning("Scene name is empty! Please assign a scene name.");
        }
    }

    private IEnumerator LoadSceneWithDelay()
    {
        yield return new WaitForSeconds(delayValue);
        SceneManager.LoadScene(sceneName);
    }
}
