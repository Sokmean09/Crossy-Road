
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    public bool IsGameOver => isGameOver;

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text runCoinsText;

    private bool isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        int finalScore = ScoreManager.Instance != null
            ? ScoreManager.Instance.CurrentScore : 0;

        int highScore = ScoreManager.Instance != null
            ? ScoreManager.Instance.HighScore : 0;

        int runCoins = CoinManager.Instance != null
            ? CoinManager.Instance.CoinsCollected : 0;

        if (finalScoreText != null)
            finalScoreText.text = finalScore.ToString();

        if (highScoreText != null)
            highScoreText.text = highScore.ToString();

        if (runCoinsText != null)
            runCoinsText.text = runCoins.ToString();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
