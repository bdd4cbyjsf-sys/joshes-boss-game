
using UnityEngine;
using TMPro;

public class SECONDSBEFOREDETINATION : MonoBehaviour
{
    [Header("Countdown Settings")]
    [Min(0)]
    public int countdownValue = 10;

    [Header("UI")]
    public TMP_Text countdownText;

    private float timer;
    private bool countdownFinished = false;

    void Start()
    {
        timer = countdownValue;
        UpdateDisplay();
    }

    void Update()
    {
        if (countdownFinished)
            return;

        if (timer > 0)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                timer = 0;
                countdownFinished = true;
            }

            UpdateDisplay();
        }
    }

    void UpdateDisplay()
    {
        if (countdownText != null)
        {
            countdownText.text =
                "SECONDS BEFORE RAGE DETINATION: " +
                Mathf.CeilToInt(timer).ToString("00");
        }
    }
}
