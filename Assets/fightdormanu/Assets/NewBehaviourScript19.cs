using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTracker : MonoBehaviour
{
    private static SceneTracker instance;

    // Store current scene name
    public string currentSceneName;

    void Awake()
    {
        // Singleton pattern to persist between scenes
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Track the current scene at startup
        currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentSceneName = scene.name;
        Debug.Log($"SceneTracker: Now in scene '{currentSceneName}'");
    }

    // Safe method to load a scene by name
    public void SafeLoadScene(string sceneName)
    {
        if (sceneName == currentSceneName)
        {
            Debug.LogWarning($"SceneTracker: Scene '{sceneName}' is already loaded. No action taken.");
            return;
        }

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"SceneTracker: Scene '{sceneName}' could not be found or is not in build settings!");
        }
    }
}
