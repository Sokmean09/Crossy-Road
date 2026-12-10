
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pausePanel;

    public static bool IsPaused { get; private set; }

    private float previousTimeScale = 1f;

    private bool IsGameOver =>
        GameOverManager.Instance != null &&
        GameOverManager.Instance.IsGameOver;

    private void Awake()
    {
        IsPaused = false;

        if (Time.timeScale <= 0f)
            Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void Update()
    {
        // Never allow pausing or toggling pause after Game Over.
        if (IsGameOver)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void PauseGame()
    {
        if (IsPaused || IsGameOver)
            return;

        IsPaused = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Debug.Log("Game Paused");
    }

    public void ResumeGame()
    {
        if (!IsPaused)
            return;

        IsPaused = false;

        Time.timeScale = previousTimeScale;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Debug.Log("Game Resumed");
    }

    public void TogglePause()
    {
        if (IsGameOver)
            return;

        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    private void OnDestroy()
    {
        if (IsPaused)
        {
            Time.timeScale = 1f;
            IsPaused = false;
        }
    }
}
