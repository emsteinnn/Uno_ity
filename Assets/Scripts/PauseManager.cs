using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [Header("Pause Menu")]
    public GameObject pausePanel;
    public Button resumeButton;
    public Button optionsButton;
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
        // Setup button listeners
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);
        
        if (optionsButton != null)
            optionsButton.onClick.AddListener(OpenOptions);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitToMenu);

        // Hide pause menu at start
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    void Update()
    {
        // Press ESC to pause/unpause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (pausePanel == null) return;

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // Freeze game
        
        // Also pause the game timer if it exists
        if (GameTimer.Instance != null)
            GameTimer.Instance.PauseTimer();

        Debug.Log("Game paused");
    }

    public void ResumeGame()
    {
        if (pausePanel == null) return;

        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f; // Resume game
        
        // Resume the game timer if it exists
        if (GameTimer.Instance != null)
            GameTimer.Instance.ResumeTimer();

        Debug.Log("Game resumed");
    }

    public void OpenOptions()
    {
        // Hide pause menu and show options
        if (pausePanel != null)
            pausePanel.SetActive(false);
        
        OptionsManager optionsManager = FindObjectOfType<OptionsManager>();
        if (optionsManager != null)
            optionsManager.ShowOptions();
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f; // Make sure time is running
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}
