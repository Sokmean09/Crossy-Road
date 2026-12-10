using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private const string HighScoreKey = "HighScore";

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    private int startingZ;
    private int currentScore;
    private int furthestZ;

    public int CurrentScore => currentScore;
    public int HighScore { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateUI();
    }

    public void Initialize(int playerStartingZ)
    {
        startingZ = playerStartingZ;
        furthestZ = playerStartingZ;
        currentScore = 0;

        UpdateUI();
    }

    public void UpdateScore(int playerZ)
    {
        if (playerZ <= furthestZ)
            return;

        furthestZ = playerZ;
        currentScore = furthestZ - startingZ;

        if (currentScore > HighScore)
        {
            HighScore = currentScore;

            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = currentScore.ToString();

        if (highScoreText != null)
            highScoreText.text = HighScore.ToString();
    }
}