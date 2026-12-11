using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitchOnTouch : MonoBehaviour
{
    [Tooltip("Name of the scene to load")]
    public string sceneToLoad;

    [Header("Easy Mode")]
    [Tooltip("Unchecked by default in the inspector. At runtime this follows the Player Settings difficulty.")]
    public bool easyMode = false;

    [Tooltip("How much damage the player takes per hit while Easy Mode is on.")]
    [Min(1)]
    public int damagePerHit = 40;

    private int lastManagerMode = -1;

    private void OnEnable()
    {
        lastManagerMode = -1;
        SyncDifficulty();
    }

    private void Update()
    {
        SyncDifficulty();
    }

    private void SyncDifficulty()
    {
        if (GameSettingsManager.Instance == null)
        {
            easyMode = PlayerPrefs.GetInt("PlayerSettings.EasyMode", 0) == 1;
            return;
        }

        int mode = GameSettingsManager.Instance.EasyMode ? 1 : 0;
        if (mode == lastManagerMode) return;

        lastManagerMode = mode;
        easyMode = mode == 1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (!easyMode)
        {
            SceneManager.LoadScene(sceneToLoad);
            return;
        }

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null) health = other.gameObject.AddComponent<PlayerHealth>();
        health.TakeDamage(damagePerHit, sceneToLoad);
    }
}
