using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FieldButtonController : MonoBehaviour
{
    [Header("UI Button")]
    public Button targetButton;
    private Color originalColor;

    [Header("Timing")]
    public float fieldDuration = 7.5f;
    public float buttonCooldown = 20f;

    private bool isOnCooldown = false;

    private void Start()
    {
        if (targetButton == null)
            targetButton = GetComponent<Button>();

        if (targetButton != null)
        {
            originalColor = targetButton.image.color;
            targetButton.onClick.AddListener(OnButtonClick);
        }
    }

    private void OnButtonClick()
    {
        if (isOnCooldown) return;

        StartCoroutine(HandleFieldRoutine());
        StartCoroutine(HandleButtonCooldown());
    }

    private IEnumerator HandleFieldRoutine()
    {
        // --- Enable all "FIELD" objects in loaded scenes ---
        foreach (GameObject field in FindObjectsNamedInAllScenes("FIELD"))
            field.SetActive(true);

        // --- Disable all Player BoxColliders ---
        foreach (GameObject player in FindObjectsNamedInAllScenes("Player"))
        {
            BoxCollider box = player.GetComponent<BoxCollider>();
            if (box) box.enabled = false;
        }

        yield return new WaitForSeconds(fieldDuration);

        // --- Revert changes ---
        foreach (GameObject field in FindObjectsNamedInAllScenes("FIELD"))
            field.SetActive(false);

        foreach (GameObject player in FindObjectsNamedInAllScenes("Player"))
        {
            BoxCollider box = player.GetComponent<BoxCollider>();
            if (box) box.enabled = true;
        }
    }

    private IEnumerator HandleButtonCooldown()
    {
        isOnCooldown = true;

        // Turn button black & disable interaction
        targetButton.interactable = false;
        targetButton.image.color = Color.black;

        yield return new WaitForSeconds(buttonCooldown);

        // Restore color & re-enable button
        targetButton.image.color = originalColor;
        targetButton.interactable = true;

        isOnCooldown = false;
    }

    private static GameObject[] FindObjectsNamedInAllScenes(string name)
    {
        var foundObjects = new System.Collections.Generic.List<GameObject>();

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;

            foreach (GameObject rootObj in scene.GetRootGameObjects())
            {
                // Search recursively for matching name
                FindObjectsByNameRecursive(rootObj.transform, name, foundObjects);
            }
        }

        return foundObjects.ToArray();
    }

    private static void FindObjectsByNameRecursive(Transform parent, string name, System.Collections.Generic.List<GameObject> results)
    {
        if (parent.name == name)
            results.Add(parent.gameObject);

        foreach (Transform child in parent)
            FindObjectsByNameRecursive(child, name, results);
    }
}
