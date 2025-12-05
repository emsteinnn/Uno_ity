using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    public static PauseMenuUI Instance;

    [Header("UI References")]
    public GameObject pauseMenuPanel;
    public Button pauseButton; // The button visible during gameplay
    public Button resumeButton;
    public Button mainMenuButton;
    public Button quitButton;

    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Hide pause menu at start
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        // Setup button listeners
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(PauseGame);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(ResumeGame);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    void Update()
    {
        // Listen for ESC key to toggle pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;

        // Show pause menu
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }

        // Hide the pause button while paused
        if (pauseButton != null)
        {
            pauseButton.gameObject.SetActive(false);
        }

        // Pause the timer
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.PauseTimer();
        }

        // Disable player input (optional - you can keep this to prevent playing while paused)
        // Time.timeScale = 0f; // This would freeze ALL game logic, animations, etc.

        Debug.Log("Game Paused");
    }

    public void ResumeGame()
    {
        isPaused = false;

        // Hide pause menu
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        // Show the pause button again
        if (pauseButton != null)
        {
            pauseButton.gameObject.SetActive(true);
        }

        // Resume the timer
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.ResumeTimer();
        }

        // Re-enable player input
        // Time.timeScale = 1f;

        Debug.Log("Game Resumed");
    }

    public void GoToMainMenu()
    {
        // Resume time before changing scenes
        Time.timeScale = 1f;

        // Note: Game data is automatically saved by GameDataCollector
        // when the game ends or scene changes

        SceneManager.LoadScene("Menu"); // Change to your menu scene name
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");

        // Note: Game data is automatically saved by GameDataCollector
        // when the game ends or scene changes

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}
