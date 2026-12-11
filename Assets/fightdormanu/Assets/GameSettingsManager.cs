using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSettingsManager : MonoBehaviour
{
    [Serializable]
    public class SkinOption
    {
        public string displayName = "Skin";
        public Sprite idleSprite;
        public RuntimeAnimatorController animatorController;
        public int price = 0;
    }

    public static GameSettingsManager Instance { get; private set; }

    public static bool EasyModeActive
    {
        get { return Instance != null ? Instance.EasyMode : PlayerPrefs.GetInt(EasyModeKey, 0) == 1; }
    }

    [Header("Skins")]
    public SkinOption[] skins = new SkinOption[0];

    [Header("Player")]
    public string playerTag = "Player";
    public bool matchSkinToHitbox = true;

    [Header("Scanning")]
    public bool scanForPlayers = true;
    public float scanInterval = 0.75f;

    private const string SelectedSkinKey = "PlayerSettings.SelectedSkin";
    private const string SkinUnlockedKey = "PlayerSettings.SkinUnlocked.";
    private const string EasyModeKey = "PlayerSettings.EasyMode";
    private const string AdminAttemptsKey = "PlayerSettings.AdminAttempts";
    private const string AdminLockUntilKey = "PlayerSettings.AdminLockUntil";
    private const string AdminCode = "2153";
    private const int AdminMaxAttempts = 3;
    private const int AdminLockMinutes = 10;

    private int selectedIndex;

    public bool EasyMode { get; private set; }
    public int SelectedIndex { get { return selectedIndex; } }
    public int SkinCount { get { return skins != null ? skins.Length : 0; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("Game Settings");
        go.AddComponent<GameSettingsManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        EasyMode = PlayerPrefs.GetInt(EasyModeKey, 0) == 1;
        selectedIndex = PlayerPrefs.GetInt(SelectedSkinKey, 0);
        if (selectedIndex < 0) selectedIndex = 0;

        SceneManager.sceneLoaded += HandleSceneLoaded;
        StartCoroutine(ScanLoop());
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Instance = null;
        }
    }

    public void ConfigureSkins(SkinOption[] options)
    {
        if (options == null || options.Length == 0) return;

        skins = options;
        if (selectedIndex < 0 || selectedIndex >= skins.Length) selectedIndex = 0;
        PlayerPrefs.SetInt(SkinUnlockedKey + 0, 1);
        PlayerPrefs.Save();
        ApplySelectedSkin();
    }

    public SkinOption GetSkin(int index)
    {
        if (skins == null || index < 0 || index >= skins.Length) return null;
        return skins[index];
    }

    public bool IsUnlocked(int index)
    {
        if (index == 0) return true;
        return PlayerPrefs.GetInt(SkinUnlockedKey + index, 0) == 1;
    }

    public bool SelectSkin(int index)
    {
        if (GetSkin(index) == null) return false;
        if (!IsUnlocked(index)) return false;

        selectedIndex = index;
        PlayerPrefs.SetInt(SelectedSkinKey, selectedIndex);
        PlayerPrefs.Save();
        ApplySelectedSkin();
        return true;
    }

    public bool PurchaseOrSelectSkin(int index)
    {
        SkinOption skin = GetSkin(index);
        if (skin == null) return false;

        if (!IsUnlocked(index))
        {
            if (GetCoins() < skin.price) return false;
            SpendCoins(skin.price);
            PlayerPrefs.SetInt(SkinUnlockedKey + index, 1);
            PlayerPrefs.Save();
        }

        return SelectSkin(index);
    }

    public void ApplySelectedSkin()
    {
        SkinOption skin = GetSkin(selectedIndex);
        if (skin == null || skin.animatorController == null) return;

        GameObject[] players = FindPlayers();
        for (int i = 0; i < players.Length; i++)
        {
            GameObject player = players[i];
            if (player == null) continue;

            Animator animator = player.GetComponent<Animator>();
            if (animator == null) animator = player.GetComponentInChildren<Animator>(true);
            if (animator == null) animator = player.AddComponent<Animator>();
            if (animator.runtimeAnimatorController != skin.animatorController)
                animator.runtimeAnimatorController = skin.animatorController;

            if (matchSkinToHitbox)
                EnsureHitboxFitter(player);
        }
    }

    private void EnsureHitboxFitter(GameObject player)
    {
        if (player == null) return;

        PlayerHitboxSpriteFitter fitter = player.GetComponent<PlayerHitboxSpriteFitter>();
        if (fitter == null) fitter = player.AddComponent<PlayerHitboxSpriteFitter>();
        fitter.Configure(playerTag);
    }

    public void SetEasyMode(bool easy)
    {
        EasyMode = easy;
        PlayerPrefs.SetInt(EasyModeKey, easy ? 1 : 0);
        PlayerPrefs.Save();
        ApplyDifficulty();
    }

    public void ToggleDifficulty()
    {
        SetEasyMode(!EasyMode);
    }

    public void ApplyDifficulty()
    {
        if (EasyMode)
        {
            EnsureHealthBars();
            return;
        }

        GameObject[] players = FindPlayers();
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] == null) continue;
            PlayerHealth health = players[i].GetComponent<PlayerHealth>();
            if (health != null) Destroy(health);
        }
    }

    public GameObject[] FindPlayers()
    {
        try
        {
            return GameObject.FindGameObjectsWithTag(playerTag);
        }
        catch (UnityException)
        {
            return new GameObject[0];
        }
    }

    public int GetCoins()
    {
        if (CoinManager.Instance != null) return CoinManager.Instance.GetCoinCount();
        return PlayerPrefs.GetInt("CoinCount", 0);
    }

    public void SpendCoins(int amount)
    {
        if (amount <= 0) return;

        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.AddCoin(-amount);
            return;
        }

        int coins = Mathf.Max(0, PlayerPrefs.GetInt("CoinCount", 0) - amount);
        PlayerPrefs.SetInt("CoinCount", coins);
        PlayerPrefs.Save();
    }

    public int AdminAttemptsLeft
    {
        get
        {
            int used = PlayerPrefs.GetInt(AdminAttemptsKey, 0);
            return Mathf.Max(0, AdminMaxAttempts - used);
        }
    }

    public bool IsAdminLocked(out int secondsLeft)
    {
        secondsLeft = 0;

        long ticks;
        if (!long.TryParse(PlayerPrefs.GetString(AdminLockUntilKey, "0"), out ticks) || ticks <= 0)
            return false;

        DateTime until = new DateTime(ticks, DateTimeKind.Utc);
        double remaining = (until - DateTime.UtcNow).TotalSeconds;
        if (remaining <= 0)
        {
            ResetAdmin();
            return false;
        }

        secondsLeft = Mathf.CeilToInt((float)remaining);
        return true;
    }

    public bool TryAdminCode(string code, out string message)
    {
        int secondsLeft;
        if (IsAdminLocked(out secondsLeft))
        {
            message = "Locked. Try again in " + FormatTime(secondsLeft) + ".";
            return false;
        }

        if (code != null && code.Trim() == AdminCode)
        {
            ResetAdmin();
            message = "Access granted. Loading admin room...";
            return true;
        }

        int used = PlayerPrefs.GetInt(AdminAttemptsKey, 0) + 1;
        PlayerPrefs.SetInt(AdminAttemptsKey, used);

        if (used >= AdminMaxAttempts)
        {
            PlayerPrefs.SetString(AdminLockUntilKey, DateTime.UtcNow.AddMinutes(AdminLockMinutes).Ticks.ToString());
            PlayerPrefs.Save();
            message = "Too many attempts. Locked for " + AdminLockMinutes + " minutes.";
        }
        else
        {
            PlayerPrefs.Save();
            message = "Wrong code. " + (AdminMaxAttempts - used) + " attempt(s) left.";
        }

        return false;
    }

    public void ResetAdmin()
    {
        PlayerPrefs.DeleteKey(AdminAttemptsKey);
        PlayerPrefs.DeleteKey(AdminLockUntilKey);
        PlayerPrefs.Save();
    }

    public static string FormatTime(int seconds)
    {
        if (seconds < 0) seconds = 0;
        int minutes = seconds / 60;
        int secs = seconds % 60;
        return minutes + ":" + secs.ToString("00");
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplySelectedSkin();
        ApplyDifficulty();
    }

    private IEnumerator ScanLoop()
    {
        WaitForSeconds wait = new WaitForSeconds(Mathf.Max(0.1f, scanInterval));

        while (true)
        {
            if (scanForPlayers)
            {
                ApplySelectedSkin();
                if (EasyMode) EnsureHealthBars();
            }

            yield return wait;
        }
    }

    private void EnsureHealthBars()
    {
        GameObject[] players = FindPlayers();
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] == null) continue;
            if (players[i].GetComponent<PlayerHealth>() == null)
                players[i].AddComponent<PlayerHealth>();
        }
    }
}
