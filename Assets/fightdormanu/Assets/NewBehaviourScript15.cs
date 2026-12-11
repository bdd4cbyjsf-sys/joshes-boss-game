using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class AutoClickButtonController : MonoBehaviour
{
    [Header("Button References")]
    public Button button1; // The button this script is attached to

    [Header("Timing Settings")]
    public float autoClickDuration = 25f; // How long to auto-click Button 2
    public float clickInterval = 0.5f;    // Wait before each automatic click

    private RandomButtonActivator randomButtonActivator;
    private bool isRunning = false;
    private Color originalColor;

    void Awake()
    {
        // Keep the button between scenes
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (button1 == null)
            button1 = GetComponent<Button>();

        if (button1 == null)
        {
            Debug.LogError("Button 1 not assigned or missing Button component.");
            return;
        }

        originalColor = button1.image.color;

        // Subscribe to scene changes to re-find the target
        SceneManager.sceneLoaded += OnSceneLoaded;

        FindRandomActivator();

        button1.onClick.AddListener(OnButton1Click);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(FindRandomActivatorDelayed());
    }

    private IEnumerator FindRandomActivatorDelayed()
    {
        yield return new WaitForSeconds(0.2f);
        FindRandomActivator();
    }

    private void FindRandomActivator()
    {
        GameObject randomObj = GameObject.FindGameObjectWithTag("RANDOM");
        if (randomObj == null)
        {
            Debug.LogWarning("No GameObject with tag 'RANDOM' found in scene.");
            randomButtonActivator = null;
            return;
        }

        randomButtonActivator = randomObj.GetComponent<RandomButtonActivator>();

        if (randomButtonActivator == null)
        {
            Debug.LogError("GameObject with tag 'RANDOM' does not have a RandomButtonActivator component!");
        }
        else
        {
            Debug.Log($"Found RandomButtonActivator on {randomObj.name}");
        }
    }

    void OnButton1Click()
    {
        if (isRunning)
        {
            Debug.LogWarning("Auto-clicker already running.");
            return;
        }

        if (randomButtonActivator == null)
        {
            FindRandomActivator();
            if (randomButtonActivator == null)
            {
                Debug.LogWarning("RandomButtonActivator not found yet.");
                return;
            }
        }

        // Immediately disable and recolor the button
        button1.interactable = false;
        button1.image.color = Color.black;

        StartCoroutine(AutoClickRoutine());
    }

    private IEnumerator AutoClickRoutine()
    {
        isRunning = true;
        float timer = 0f;

        if (randomButtonActivator == null)
        {
            Debug.LogError("RandomButtonActivator missing during auto-click routine!");
            RestoreButton1();
            yield break;
        }

        Button button2 = randomButtonActivator.targetButton;
        if (button2 == null)
        {
            Debug.LogError("RandomButtonActivator has no targetButton assigned!");
            RestoreButton1();
            yield break;
        }

        Debug.Log("Auto-clicking Button 2 started.");

        // --- Auto-click Button 2 for a set duration ---
        while (timer < autoClickDuration)
        {
            yield return new WaitForSeconds(clickInterval);
            timer += clickInterval;

            if (button2 != null && button2.gameObject.activeInHierarchy && button2.interactable)
            {
                button2.onClick.Invoke();
                Debug.Log("Auto-clicked Button 2");
            }
        }

        Debug.Log("Auto-clicking finished.");

        // --- Short wait before restoring Button 1 ---
        yield return new WaitForSeconds(0.5f); // tiny wait to prevent instant restore
        RestoreButton1();
    }

    private void RestoreButton1()
    {
        if (button1 != null)
        {
            button1.image.color = originalColor;
            button1.interactable = true;
            Debug.Log("Button 1 re-enabled.");
        }
        else
        {
            Debug.LogWarning("Button1 reference missing when trying to restore it.");
        }

        isRunning = false;
    }
}
