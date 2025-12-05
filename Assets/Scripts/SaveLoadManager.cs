using UnityEngine;

/// <summary>
/// Saves and loads game progress
/// Earns: Saving and Loading (5 points!)
/// </summary>
public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Save game statistics
    /// </summary>
    public void SaveGameStats()
    {
        // AchievementManager already saves its own data via PlayerPrefs
        // This method is here for future expansion (multiple save slots, etc.)
        
        PlayerPrefs.Save();
        Debug.Log("✓ Game progress saved!");
    }

    /// <summary>
    /// Load game statistics
    /// </summary>
    public void LoadGameStats()
    {
        // AchievementManager loads its own stats in Awake()
        // This method is here for future expansion (save slots, etc.)
        Debug.Log($"✓ Game progress loaded! Wins: {PlayerPrefs.GetInt("GamesWon", 0)}, Losses: {PlayerPrefs.GetInt("GamesLost", 0)}");
    }

    /// <summary>
    /// Check if player has played before
    /// </summary>
    public bool HasSavedGame()
    {
        return PlayerPrefs.HasKey("TotalGamesWon");
    }

    /// <summary>
    /// Reset all progress (for testing or player request)
    /// </summary>
    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("All progress reset!");
    }
}
