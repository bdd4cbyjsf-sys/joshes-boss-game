
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class SceneRandomiser : MonoBehaviour
{
    [System.Serializable]
    public class SceneOption
    {
        public string sceneDisplayName;
        public Sprite sceneSprite;
        public string sceneToLoad;
    }

    [Header("Scene Options")]
    public SceneOption[] sceneOptions;

    [Header("UI")]
    public GameObject temporaryImage;
    public Image resultImage;
    public TMP_Text resultText;

    [Header("Buttons")]
    public Button randomiseButton;
    public Button enableAndSwitchButton;

    [Header("Object to Enable")]
    public GameObject objectToEnable;

    [Header("Timing")]
    public float temporaryImageDuration = 2f;
    public float sceneSwitchDelay = 1.6f;

    private SceneOption selectedScene;
    private bool isSwitchingScene;

    private void Awake()
    {
        if (temporaryImage != null)
            temporaryImage.SetActive(false);

        if (resultImage != null)
            resultImage.gameObject.SetActive(false);

        if (resultText != null)
            resultText.gameObject.SetActive(false);

        if (enableAndSwitchButton != null)
            enableAndSwitchButton.interactable = false;
    }

    public void StartRandomise()
    {
        if (isSwitchingScene || sceneOptions == null ||
            sceneOptions.Length == 0)
        {
            Debug.LogWarning("No scenes assigned to SceneRandomiser.");
            return;
        }

        StopAllCoroutines();
        StartCoroutine(RandomiseRoutine());
    }

    private IEnumerator RandomiseRoutine()
    {
        if (temporaryImage != null)
            temporaryImage.SetActive(true);

        if (resultImage != null)
            resultImage.gameObject.SetActive(false);

        if (resultText != null)
            resultText.gameObject.SetActive(false);

        if (enableAndSwitchButton != null)
            enableAndSwitchButton.interactable = false;

        yield return new WaitForSeconds(temporaryImageDuration);

        if (temporaryImage != null)
            temporaryImage.SetActive(false);

        selectedScene = sceneOptions[
            Random.Range(0, sceneOptions.Length)
        ];

        if (resultImage != null)
        {
            resultImage.sprite = selectedScene.sceneSprite;
            resultImage.gameObject.SetActive(true);
        }

        if (resultText != null)
        {
            resultText.text = selectedScene.sceneDisplayName;
            resultText.gameObject.SetActive(true);
        }

        if (enableAndSwitchButton != null)
            enableAndSwitchButton.interactable = true;
    }

    public void EnableAndSwitchScene()
    {
        if (isSwitchingScene || selectedScene == null)
            return;

        StartCoroutine(EnableAndSwitchRoutine());
    }

    private IEnumerator EnableAndSwitchRoutine()
    {
        isSwitchingScene = true;

        if (randomiseButton != null)
            randomiseButton.interactable = false;

        if (enableAndSwitchButton != null)
            enableAndSwitchButton.interactable = false;

        if (objectToEnable != null)
            objectToEnable.SetActive(true);

        yield return new WaitForSeconds(sceneSwitchDelay);

        if (!string.IsNullOrEmpty(selectedScene.sceneToLoad))
        {
            SceneManager.LoadScene(selectedScene.sceneToLoad);
        }
        else
        {
            Debug.LogError("No scene name assigned to the selected option.");
            isSwitchingScene = false;
        }
    }
}
