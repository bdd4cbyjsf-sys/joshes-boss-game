using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    private int coinCount = 0;

    [Tooltip("Scene name where 1 coin is added on load")]
    public string sceneToAddCoin = "YourSceneName";

    [Header("UI Elements")]
    public Text coinText;

    [Header("Coin Unlock Thresholds")]
    public int unlockAt6Coins = 6;
    public int unlockAt10Coins = 10;
    public int unlockAt20Coins = 20;

    [Header("Unlockable Objects")]
    public GameObject objectAt6Coins;
    public GameObject objectAt10Coins;
    public GameObject objectAt20Coins;

    private const string CoinPrefKey = "CoinCount";

    [Header("Optional: Canvas containing buttons to disable")]
    [Tooltip("Assign the Canvas that contains the buttons you want to disable in BOSSFIGHTER, Lose, or WIN scenes.")]
    public Canvas targetCanvas; // drag here

    // 🟢 Added – track which buttons this script disabled
    private List<Button> buttonsWeDisabled = new List<Button>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;

            coinCount = PlayerPrefs.GetInt(CoinPrefKey, 0);

            if (coinText == null)
                FindUIText();

            UpdateCoinUI();
            CheckCoinThresholds();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == sceneToAddCoin)
            AddCoin(1);

        if (coinText == null)
            FindUIText();

        UpdateCoinUI();
        CheckCoinThresholds();

        HandleButtonState(scene.name);
    }

    private void HandleButtonState(string sceneName)
    {
        if (targetCanvas == null) return;

        // if entering restricted scenes
        if (sceneName == "BOSSFIGHTER" || sceneName == "Lose" || sceneName == "WIN")
        {
            DisableCanvasButtons();
        }
        else
        {
            ReEnableButtonsWeDisabled();
        }
    }

    private void DisableCanvasButtons()
    {
        if (targetCanvas == null) return;

        buttonsWeDisabled.Clear();
        Button[] buttons = targetCanvas.GetComponentsInChildren<Button>(true);
        foreach (Button btn in buttons)
        {
            if (btn.interactable)
            {
                btn.interactable = false;
                buttonsWeDisabled.Add(btn); // remember we changed it
            }
        }

        Debug.Log($"CoinManager: Disabled {buttonsWeDisabled.Count} buttons in restricted scene ({targetCanvas.name}).");
    }

    private void ReEnableButtonsWeDisabled()
    {
        // only re-enable buttons this script disabled earlier
        foreach (Button btn in buttonsWeDisabled)
        {
            if (btn != null)
                btn.interactable = true;
        }
        buttonsWeDisabled.Clear();
    }

    public void AddCoin(int amount)
    {
        coinCount += amount;
        SaveCoins();
        UpdateCoinUI();
        CheckCoinThresholds();
    }

    public void ResetCoins()
    {
        coinCount = 0;
        SaveCoins();
        UpdateCoinUI();
        CheckCoinThresholds();
    }

    public int GetCoinCount() => coinCount;

    private void SaveCoins()
    {
        PlayerPrefs.SetInt(CoinPrefKey, coinCount);
        PlayerPrefs.Save();
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coinCount;
    }

    private void FindUIText()
    {
        coinText = GameObject.FindObjectOfType<Text>();
        if (coinText == null)
            Debug.LogWarning("CoinManager: No UI Text found in the scene. Please assign one manually.");
    }

    private void CheckCoinThresholds()
    {
        if (coinCount >= unlockAt6Coins && objectAt6Coins && !objectAt6Coins.activeSelf)
            objectAt6Coins.SetActive(true);

        if (coinCount >= unlockAt10Coins && objectAt10Coins && !objectAt10Coins.activeSelf)
            objectAt10Coins.SetActive(true);

        if (coinCount >= unlockAt20Coins && objectAt20Coins && !objectAt20Coins.activeSelf)
            objectAt20Coins.SetActive(true);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
