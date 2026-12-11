using UnityEngine;
using UnityEngine.UI;

public class ResetButton : MonoBehaviour
{
    [SerializeField] private Button resetButton;

    private void Start()
    {
        if (resetButton == null)
        {
            resetButton = GetComponent<Button>();
        }

        resetButton.onClick.AddListener(ResetCoins);
    }

    private void ResetCoins()
    {
        // Reset coin count in CoinManager and PlayerPrefs
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.ResetCoins();
        }
    }
}
