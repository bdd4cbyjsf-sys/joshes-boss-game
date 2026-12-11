using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SpeedBoostManager : MonoBehaviour
{
    [Header("UI Setup")]
    public Button boostButton;   // ← DRAG YOUR BUTTON HERE IN INSPECTOR

    [Header("Speed Boost Settings")]
    public float duration = 35f;
    public float boostMultiplier = 3f;
    public float slowTimeScale = 0.5f;
    public float buttonCooldown = 28.5f;

    private float originalPlayerSpeed;
    private float originalTimeScale;
    private bool isBoostActive = false;

    void Awake()
    {
        if (boostButton == null)
        {
            Debug.LogError("Boost button not assigned in Inspector!");
            return;
        }

        DontDestroyOnLoad(boostButton.gameObject);

        boostButton.onClick.RemoveAllListeners();
        boostButton.onClick.AddListener(ActivateSpeedBoost);
    }

    void ActivateSpeedBoost()
    {
        if (isBoostActive) return;

        StartCoroutine(SpeedBoostRoutine());
        StartCoroutine(ButtonCooldownRoutine());
    }

    IEnumerator SpeedBoostRoutine()
    {
        isBoostActive = true;
        originalTimeScale = Time.timeScale;

        // --- Find player by tag ---
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        bool boostedPlayer = false;

        if (player != null)
        {
            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            Simple2DMovement sm = player.GetComponent<Simple2DMovement>();

            if (pm != null)
            {
                originalPlayerSpeed = pm.moveSpeed;
                pm.moveSpeed *= boostMultiplier;
                boostedPlayer = true;
            }
            else if (sm != null)
            {
                originalPlayerSpeed = sm.moveSpeed;
                sm.moveSpeed *= boostMultiplier;
                boostedPlayer = true;
            }
        }

        // --- Slow world ---
        Time.timeScale = slowTimeScale;

        yield return new WaitForSecondsRealtime(duration);

        // --- Reset player speed ---
        if (boostedPlayer && player != null)
        {
            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            Simple2DMovement sm = player.GetComponent<Simple2DMovement>();

            if (pm != null) pm.moveSpeed = originalPlayerSpeed;
            if (sm != null) sm.moveSpeed = originalPlayerSpeed;
        }

        // --- Reset time ---
        Time.timeScale = originalTimeScale;

        isBoostActive = false;
    }

    IEnumerator ButtonCooldownRoutine()
    {
        Color faded = new Color(0, 0, 0, 0.5f);
        ColorBlock cb = boostButton.colors;
        cb.normalColor = faded;
        cb.disabledColor = faded;
        boostButton.colors = cb;

        boostButton.interactable = false;

        yield return new WaitForSecondsRealtime(buttonCooldown);

        Color normal = Color.white;
        cb.normalColor = normal;
        cb.disabledColor = normal;
        boostButton.colors = cb;

        boostButton.interactable = true;
    }
}

