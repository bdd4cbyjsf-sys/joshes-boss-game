
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TournamentCanvas : MonoBehaviour
{
    [Serializable]
    public class Boss
    {
        public string bossName;
        public string sceneNameOverride;

        public string SceneName
        {
            get
            {
                string target = string.IsNullOrWhiteSpace(sceneNameOverride)
                    ? bossName
                    : sceneNameOverride;

                return string.IsNullOrWhiteSpace(target)
                    ? ""
                    : target.Trim();
            }
        }
    }

    public static TournamentCanvas Instance { get; private set; }

    [Header("Easy Bosses - Round 1")]
    public List<Boss> easyBosses = new List<Boss>();

    [Header("Medium Bosses - Rounds 2 and 3")]
    public List<Boss> mediumBosses = new List<Boss>();

    [Header("Hard Bosses - Round 4")]
    public List<Boss> hardBosses = new List<Boss>();

    [Header("UI References")]
    public Canvas canvas;
    public Button bossButton;
    public TMP_Text buttonText;
    public TMP_Text roundText;

    [Header("Scene Names")]
    public string tournamentSceneName = "Tournament";
    public string winSceneName = "WIN";
    public string loseSceneName = "LOSE";
    public string untouchedSceneName = "BOSSFIGHTER2";

    [Header("Power Ups Canvas")]
    public string powerUpsCanvasName = "Power Ups";

    [Header("Timing")]
    public float delayBeforeSceneLoad = 0.5f;
    public float delayAfterWin = 0.1f;

    [Header("Tournament Settings")]
    public int finalRound = 4;

    [Header("Debug")]
    public bool debugLogs = true;

    private int round = 1;
    private Boss currentBoss;

    private bool isLoading;
    private bool powerUpsAllowed;
    private bool powerUpsUnlocked;
    private bool isQuitting;
    private bool tournamentComplete;
    private bool tournamentActive;

    private Canvas powerUpsCanvas;
    private Coroutine loadRoutine;
    private Coroutine winRoutine;

    private static readonly string[] RoundWords =
    {
        "ZERO", "ONE", "TWO", "THREE", "FOUR",
        "FIVE", "SIX", "SEVEN", "EIGHT", "NINE",
        "TEN", "ELEVEN", "TWELVE", "THIRTEEN",
        "FOURTEEN", "FIFTEEN", "SIXTEEN",
        "SEVENTEEN", "EIGHTEEN", "NINETEEN", "TWENTY"
    };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning(
                "TournamentCanvas: duplicate manager detected.",
                this);

            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        FindReferences();

        if (canvas != null &&
            !canvas.transform.IsChildOf(transform))
        {
            Debug.LogError(
                "TournamentCanvas: Canvas should be a child of this manager.",
                this);
        }

        if (bossButton != null)
        {
            bossButton.onClick.RemoveListener(OnBossButtonClicked);
            bossButton.onClick.AddListener(OnBossButtonClicked);
        }
        else
        {
            Debug.LogError(
                "TournamentCanvas: Boss Button is not assigned.",
                this);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;

        FindPowerUpsCanvas();
        RefreshPowerUpsState(SceneManager.GetActiveScene().name);

        if (IsTournamentScene(SceneManager.GetActiveScene().name))
        {
            ResetToRoundOne("Startup in Tournament");
        }
        else
        {
            SetCanvasVisible(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (bossButton != null)
            bossButton.onClick.RemoveListener(OnBossButtonClicked);

        Instance = null;

        if (!isQuitting && powerUpsCanvas != null)
            powerUpsCanvas.enabled = true;
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
    }

    private void FindReferences()
    {
        if (canvas == null)
            canvas = GetComponentInChildren<Canvas>(true);

        if (canvas == null)
        {
            Debug.LogError(
                "TournamentCanvas: no Canvas assigned or found.",
                this);
            return;
        }

        if (bossButton == null)
            bossButton = canvas.GetComponentInChildren<Button>(true);

        if (buttonText == null && bossButton != null)
            buttonText = bossButton.GetComponentInChildren<TMP_Text>(true);

        if (roundText == null)
        {
            foreach (TMP_Text textItem in
                     canvas.GetComponentsInChildren<TMP_Text>(true))
            {
                if (bossButton != null &&
                    textItem.transform.IsChildOf(bossButton.transform))
                {
                    continue;
                }

                roundText = textItem;
                break;
            }
        }

        if (debugLogs)
        {
            Debug.Log(
                $"TournamentCanvas references: " +
                $"Canvas={canvas != null}, " +
                $"Button={bossButton != null}, " +
                $"ButtonText={buttonText != null}, " +
                $"RoundText={roundText != null}",
                this);
        }
    }

    private void Update()
    {
        if (powerUpsCanvas == null)
            FindPowerUpsCanvas();

        if (powerUpsCanvas != null && !powerUpsAllowed)
            powerUpsCanvas.enabled = false;
    }

    private void FindPowerUpsCanvas()
    {
        if (string.IsNullOrWhiteSpace(powerUpsCanvasName))
            return;

        foreach (Canvas item in Resources.FindObjectsOfTypeAll<Canvas>())
        {
            if (item == canvas)
                continue;

            if (!item.gameObject.scene.IsValid())
                continue;

            if (item.gameObject.name == powerUpsCanvasName)
            {
                powerUpsCanvas = item;
                return;
            }
        }
    }

    private void RefreshPowerUpsState(string sceneName)
    {
        bool isTournamentScene = IsTournamentScene(sceneName);

        bool isUntouchedScene =
            !string.IsNullOrWhiteSpace(untouchedSceneName) &&
            string.Equals(
                sceneName,
                untouchedSceneName.Trim(),
                StringComparison.OrdinalIgnoreCase);

        // Starting a tournament locks the Power Ups again.
        if (isTournamentScene)
            powerUpsUnlocked = false;

        // Reaching BOSSFIGHTER2 unlocks them, no matter how the player got there.
        else if (isUntouchedScene)
            powerUpsUnlocked = true;

        powerUpsCanvas = null;
        FindPowerUpsCanvas();

        // Stay unlocked in every non-tournament scene until Tournament reloads.
        powerUpsAllowed =
            powerUpsUnlocked &&
            !isTournamentScene;

        if (powerUpsCanvas != null)
            powerUpsCanvas.enabled = powerUpsAllowed;

        if (debugLogs)
        {
            Debug.Log(
                $"TournamentCanvas: Power Ups state for '{sceneName}'; " +
                $"unlocked={powerUpsUnlocked}, allowed={powerUpsAllowed}.",
                this);
        }
    }

    private static string RoundToWord(int value)
    {
        return value >= 0 && value < RoundWords.Length
            ? RoundWords[value]
            : value.ToString();
    }

    private void RefreshUI(string reason)
    {
        if (roundText != null)
        {
            roundText.text = "ROUND " + RoundToWord(round);
        }

        if (buttonText != null)
        {
            if (tournamentComplete)
            {
                buttonText.text = "YOU WIN";
            }
            else if (currentBoss != null)
            {
                buttonText.text = currentBoss.bossName.Trim();
            }
            else
            {
                buttonText.text = "NO BOSS";
            }
        }

        if (debugLogs)
        {
            Debug.Log(
                $"TournamentCanvas: UI refreshed ({reason}); " +
                $"round={round}, " +
                $"boss='{(currentBoss != null ? currentBoss.bossName : "NONE")}', " +
                $"complete={tournamentComplete}",
                this);
        }
    }

    private void SetCanvasVisible(bool visible)
    {
        if (canvas == null)
            return;

        if (canvas.gameObject != gameObject)
            canvas.gameObject.SetActive(visible);

        canvas.enabled = visible;
    }

    private List<Boss> GetBossListForRound()
    {
        if (round == 1)
            return easyBosses;

        if (round == 2 || round == 3)
            return mediumBosses;

        if (round == 4)
            return hardBosses;

        return null;
    }

    private void PickNewBoss()
    {
        currentBoss = null;

        List<Boss> selectedList = GetBossListForRound();

        if (selectedList == null || selectedList.Count == 0)
        {
            Debug.LogError(
                $"TournamentCanvas: no boss list configured for round {round}.",
                this);
            return;
        }

        List<Boss> validBosses = selectedList.FindAll(
            boss => boss != null &&
                    !string.IsNullOrWhiteSpace(boss.bossName));

        if (validBosses.Count == 0)
        {
            Debug.LogError(
                $"TournamentCanvas: no valid bosses in the list for round {round}.",
                this);
            return;
        }

        currentBoss = validBosses[
            UnityEngine.Random.Range(0, validBosses.Count)];

        if (debugLogs)
        {
            Debug.Log(
                $"TournamentCanvas: selected boss '{currentBoss.bossName}' " +
                $"for round {round}.",
                this);
        }
    }

    private string TournamentTarget
    {
        get
        {
            return string.IsNullOrWhiteSpace(tournamentSceneName)
                ? "Tournament"
                : tournamentSceneName.Trim();
        }
    }

    private bool IsTournamentScene(string sceneName)
    {
        return string.Equals(
            sceneName,
            TournamentTarget,
            StringComparison.OrdinalIgnoreCase);
    }

    private void OnBossButtonClicked()
    {
        if (debugLogs)
        {
            Debug.Log(
                $"TournamentCanvas: button clicked; " +
                $"loading={isLoading}, complete={tournamentComplete}",
                this);
        }

        if (isLoading)
            return;

        // The final button takes the player to BOSSFIGHTER2.
        if (tournamentComplete)
        {
            LoadFinalScene();
            return;
        }

        if (currentBoss == null)
        {
            Debug.LogError(
                "TournamentCanvas: no boss selected. Check the Inspector lists.",
                this);
            return;
        }

        string target = currentBoss.SceneName;

        if (string.IsNullOrWhiteSpace(target))
        {
            Debug.LogError(
                "TournamentCanvas: boss scene name is empty.",
                this);
            return;
        }

        if (IsTournamentScene(target) ||
            string.Equals(
                target,
                winSceneName,
                StringComparison.OrdinalIgnoreCase) ||
            string.Equals(
                target,
                loseSceneName,
                StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError(
                $"TournamentCanvas: invalid boss scene target '{target}'.",
                this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(target))
        {
            Debug.LogError(
                $"TournamentCanvas: cannot load scene '{target}'. " +
                "Check Build Profiles > Scene List.",
                this);
            return;
        }

        loadRoutine = StartCoroutine(GoToBossRoutine(target));
    }

    private void LoadFinalScene()
    {
        if (string.IsNullOrWhiteSpace(untouchedSceneName))
        {
            Debug.LogError(
                "TournamentCanvas: BOSSFIGHTER2 scene name is empty.",
                this);
            return;
        }

        string target = untouchedSceneName.Trim();

        if (!Application.CanStreamedLevelBeLoaded(target))
        {
            Debug.LogError(
                $"TournamentCanvas: cannot load final scene '{target}'. " +
                "Check Build Profiles > Scene List.",
                this);
            return;
        }

        loadRoutine = StartCoroutine(GoToBossRoutine(target));
    }

    private IEnumerator GoToBossRoutine(string target)
    {
        isLoading = true;

        if (bossButton != null)
            bossButton.interactable = false;

        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, delayBeforeSceneLoad));

        if (!Application.CanStreamedLevelBeLoaded(target))
        {
            Debug.LogError(
                $"TournamentCanvas: scene '{target}' is not loadable.",
                this);

            isLoading = false;

            if (bossButton != null)
                bossButton.interactable = true;

            loadRoutine = null;
            yield break;
        }

        if (debugLogs)
        {
            Debug.Log(
                $"TournamentCanvas: loading scene '{target}'.",
                this);
        }

        SceneManager.LoadScene(target, LoadSceneMode.Single);
        loadRoutine = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (debugLogs)
        {
            Debug.Log(
                $"TournamentCanvas: scene loaded '{scene.name}'.",
                this);
        }

        RefreshPowerUpsState(scene.name);

        if (IsTournamentScene(scene.name))
        {
            ResetToRoundOne("Tournament scene loaded");
            return;
        }

        if (string.Equals(
            scene.name,
            winSceneName,
            StringComparison.OrdinalIgnoreCase))
        {
            if (loadRoutine != null)
            {
                StopCoroutine(loadRoutine);
                loadRoutine = null;
            }

            if (!tournamentActive)
            {
                isLoading = false;

                if (bossButton != null)
                    bossButton.interactable = true;

                SetCanvasVisible(false);
                return;
            }

            if (winRoutine != null)
                StopCoroutine(winRoutine);

            winRoutine = StartCoroutine(WinRoutine());
            return;
        }

        bool isUntouchedScene =
            !string.IsNullOrWhiteSpace(untouchedSceneName) &&
            string.Equals(
                scene.name,
                untouchedSceneName.Trim(),
                StringComparison.OrdinalIgnoreCase);

        if (isUntouchedScene)
        {
            tournamentActive = false;
            tournamentComplete = false;

            if (winRoutine != null)
            {
                StopCoroutine(winRoutine);
                winRoutine = null;
            }
        }

        if (loadRoutine != null)
        {
            StopCoroutine(loadRoutine);
            loadRoutine = null;
        }

        isLoading = false;

        SetCanvasVisible(false);
    }

    private void ResetToRoundOne(string reason)
    {
        if (loadRoutine != null)
        {
            StopCoroutine(loadRoutine);
            loadRoutine = null;
        }

        if (winRoutine != null)
        {
            StopCoroutine(winRoutine);
            winRoutine = null;
        }

        round = 1;
        currentBoss = null;
        isLoading = false;
        tournamentComplete = false;
        tournamentActive = true;

        PickNewBoss();
        RefreshUI(reason);

        if (bossButton != null)
            bossButton.interactable = currentBoss != null;

        SetCanvasVisible(true);
    }

    private IEnumerator WinRoutine()
    {
        isLoading = true;

        if (bossButton != null)
            bossButton.interactable = false;

        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, delayAfterWin));

        // The final round has been won.
        if (round >= finalRound)
        {
            tournamentComplete = true;
            currentBoss = null;

            RefreshUI("Final round completed");

            isLoading = false;

            if (bossButton != null)
                bossButton.interactable = true;

            SetCanvasVisible(true);

            winRoutine = null;
            yield break;
        }

        // Advance to the next round.
        round++;

        PickNewBoss();
        RefreshUI("WIN scene loaded");

        isLoading = false;

        if (bossButton != null)
            bossButton.interactable = currentBoss != null;

        SetCanvasVisible(true);

        winRoutine = null;
    }
}
