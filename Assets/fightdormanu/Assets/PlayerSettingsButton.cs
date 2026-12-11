using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerSettingsButton : MonoBehaviour
{
    [Header("Setup")]
    public Button settingsButton;
    public string playerSettingsScene = "PlayerSettings";

    private void Awake()
    {
        if (settingsButton == null) settingsButton = GetComponent<Button>();
        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
    }

    private void OnDestroy()
    {
        if (settingsButton != null) settingsButton.onClick.RemoveListener(OpenSettings);
    }

    public void OpenSettings()
    {
        if (string.IsNullOrEmpty(playerSettingsScene)) return;
        SceneManager.LoadScene(playerSettingsScene);
    }
}
