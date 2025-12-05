using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameEndUI : MonoBehaviour
{
    public static GameEndUI Instance;

    [Header("End Game Screens")]
    public GameObject winScreen;     // Your "You Win!" screen
    public GameObject loseScreen;    // Your "You Lose!" screen

    [Header("Optional Buttons (if not already in your screens)")]
    public Button playAgainButton;
    public Button mainMenuButton;
    
    [Header("Speedrun Timer Display")]
    public TextMeshProUGUI winTimeText;  // Shows time on win screen
    public TextMeshProUGUI loseTimeText; // Shows time on lose screen

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("GameEndUI Instance created successfully!");
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Make sure screens are hidden at start
        if (winScreen != null) 
        {
            winScreen.SetActive(false);
            Debug.Log("Win screen found and hidden at start.");
        }
        else
        {
            Debug.LogError("WIN SCREEN IS NOT ASSIGNED! Please assign it in the Inspector.");
        }
        
        if (loseScreen != null) 
        {
            loseScreen.SetActive(false);
            Debug.Log("Lose screen found and hidden at start.");
        }
        else
        {
            Debug.LogError("LOSE SCREEN IS NOT ASSIGNED! Please assign it in the Inspector.");
        }
    }

    void Start()
    {
        // Hook up buttons if they exist
        if (playAgainButton != null)
        {
            playAgainButton.onClick.AddListener(RestartGame);
            Debug.Log("Play Again button listener added");
        }
        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(ReturnToMenu);
            Debug.Log("Main Menu button listener added");
        }

        // Try to auto-find buttons in win/lose screens if not assigned
        SetupButtonsInScreen(winScreen, "Win Screen");
        SetupButtonsInScreen(loseScreen, "Lose Screen");
    }

    private void SetupButtonsInScreen(GameObject screen, string screenName)
    {
        if (screen == null) return;

        // Find all buttons in this screen
        Button[] buttons = screen.GetComponentsInChildren<Button>(true);
        
        foreach (Button btn in buttons)
        {
            string buttonName = btn.gameObject.name.ToLower();
            
            // Check if it's a "Play Again" button
            if (buttonName.Contains("playagain") || buttonName.Contains("play again") || buttonName.Contains("retry") || buttonName.Contains("restart"))
            {
                btn.onClick.RemoveAllListeners(); // Clear any existing listeners
                btn.onClick.AddListener(RestartGame);
                Debug.Log($"[{screenName}] Auto-connected '{btn.gameObject.name}' to RestartGame()");
            }
            // Check if it's a "Main Menu" button
            else if (buttonName.Contains("menu") || buttonName.Contains("mainmenu") || buttonName.Contains("main menu") || buttonName.Contains("quit"))
            {
                btn.onClick.RemoveAllListeners(); // Clear any existing listeners
                btn.onClick.AddListener(ReturnToMenu);
                Debug.Log($"[{screenName}] Auto-connected '{btn.gameObject.name}' to ReturnToMenu()");
            }
        }
    }

    /// <summary>
    /// Show the win screen
    /// </summary>
    public void ShowWinScreen()
    {
        Debug.Log("==================");
        Debug.Log("SHOWING WIN SCREEN!");
        Debug.Log("==================");
        
        // Stop background music
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            Debug.Log("[GameEndUI] Music stopped for win screen");
        }
        
        if (winScreen != null)
        {
            winScreen.SetActive(true);
            Debug.Log($"Win screen activated! IsActive: {winScreen.activeSelf}");
        }
        else
        {
            Debug.LogError("WIN SCREEN IS NULL! Cannot show win screen. Please assign it in the Inspector.");
        }

        // Show final time (speedrun feature)
        if (winTimeText != null && GameTimer.Instance != null)
        {
            float finalTime = GameTimer.Instance.GetElapsedTime();
            int minutes = Mathf.FloorToInt(finalTime / 60f);
            int seconds = Mathf.FloorToInt(finalTime % 60f);
            winTimeText.text = $"Your Time: {minutes:00}:{seconds:00}";
        }

        // Hide lose screen just in case
        if (loseScreen != null)
        {
            loseScreen.SetActive(false);
        }
    }

    /// <summary>
    /// Show the lose screen
    /// </summary>
    public void ShowLoseScreen()
    {
        Debug.Log("==================");
        Debug.Log("SHOWING LOSE SCREEN!");
        Debug.Log("==================");
        
        // Stop background music
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            Debug.Log("[GameEndUI] Music stopped for lose screen");
        }
        
        if (loseScreen != null)
        {
            loseScreen.SetActive(true);
            Debug.Log($"Lose screen activated! IsActive: {loseScreen.activeSelf}");
        }
        else
        {
            Debug.LogError("LOSE SCREEN IS NULL! Cannot show lose screen. Please assign it in the Inspector.");
        }

        // Show final time (speedrun feature)
        if (loseTimeText != null && GameTimer.Instance != null)
        {
            float finalTime = GameTimer.Instance.GetElapsedTime();
            int minutes = Mathf.FloorToInt(finalTime / 60f);
            int seconds = Mathf.FloorToInt(finalTime % 60f);
            loseTimeText.text = $"Your Time: {minutes:00}:{seconds:00}";
        }

        // Hide win screen just in case
        if (winScreen != null)
        {
            winScreen.SetActive(false);
        }
    }

    /// <summary>
    /// Restart the current game scene
    /// </summary>
    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Return to the main menu
    /// </summary>
    public void ReturnToMenu()
    {
        Debug.Log("Returning to menu...");
        SceneManager.LoadScene("Menu"); // Make sure your menu scene is named "Menu"
    }
}
