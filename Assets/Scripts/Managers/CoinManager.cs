using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    private const string TotalCoinsKey = "TotalCoins";

    [Header("UI")]
    [SerializeField] private TMP_Text coinText;

    public int CoinsCollected { get; private set; }
    public int TotalCoins { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        TotalCoins = PlayerPrefs.GetInt(TotalCoinsKey, 0);
        CoinsCollected = 0;

        UpdateUI();
    }

    public void CollectCoin()
    {
        CoinsCollected++;
        TotalCoins++;

        PlayerPrefs.SetInt(TotalCoinsKey, TotalCoins);
        PlayerPrefs.Save();

        UpdateUI();
    }

    public void ResetCoins()
    {
        // Resets only the current run.
        // The saved total balance remains unchanged.
        CoinsCollected = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (coinText != null)
            coinText.text = TotalCoins.ToString();
    }
}