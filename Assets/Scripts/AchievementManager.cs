using UnityEngine;
using System;
using System.Collections.Generic;

[System.Serializable]
public class Achievement
{
    public string id;
    public string title;
    public string description;
    public bool isUnlocked;
    public Sprite icon;

    public Achievement(string id, string title, string description)
    {
        this.id = id;
        this.title = title;
        this.description = description;
        this.isUnlocked = false;
    }
}

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance;

    [Header("Achievement Definitions")]
    public List<Achievement> achievements = new List<Achievement>();

    // Game statistics
    private int gamesWon = 0;
    private int gamesLost = 0;
    private int wildCardsPlayed = 0;
    // Removed unused field: calledUnoSuccessfully
    private float fastestWinTime = float.MaxValue;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAchievements();
            LoadAchievements();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeAchievements()
    {
        achievements = new List<Achievement>
        {
            new Achievement("first_win", "First Victory", "Win your first game of UNO"),
            new Achievement("speed_demon", "Speed Demon", "Win a game in under 60 seconds"),
            new Achievement("uno_master", "UNO Master", "Successfully call UNO"),
            new Achievement("wild_streak", "Wild Streak", "Play 5 wild cards in one game"),
            new Achievement("perfect_game", "Perfect Game", "Win without drawing any cards"),
            new Achievement("comeback", "Comeback King", "Win after having 10+ cards in hand"),
            new Achievement("ten_wins", "Champion", "Win 10 games total")
        };
    }

    public void UnlockAchievement(string achievementId)
    {
        Achievement achievement = achievements.Find(a => a.id == achievementId);
        
        if (achievement != null && !achievement.isUnlocked)
        {
            achievement.isUnlocked = true;
            SaveAchievements();
            ShowAchievementNotification(achievement);
            Debug.Log($"🏆 Achievement Unlocked: {achievement.title}");
        }
    }

    void ShowAchievementNotification(Achievement achievement)
    {
        // Show a popup notification (you can enhance this with UI later)
        if (AchievementNotification.Instance != null)
        {
            AchievementNotification.Instance.Show(achievement);
        }
    }

    // Track game events
    public void OnGameWon(float gameTime, bool drewCards, int maxCardsHeld)
    {
        gamesWon++;

        // First win
        if (gamesWon == 1)
            UnlockAchievement("first_win");

        // Speed demon
        if (gameTime < 60f)
        {
            UnlockAchievement("speed_demon");
            if (gameTime < fastestWinTime)
                fastestWinTime = gameTime;
        }

        // Perfect game
        if (!drewCards)
            UnlockAchievement("perfect_game");

        // Comeback
        if (maxCardsHeld >= 10)
            UnlockAchievement("comeback");

        // Champion
        if (gamesWon >= 10)
            UnlockAchievement("ten_wins");

        SaveStats();
    }

    public void OnGameLost()
    {
        gamesLost++;
        SaveStats();
    }

    public void OnWildCardPlayed()
    {
        wildCardsPlayed++;
        
        if (wildCardsPlayed >= 5)
            UnlockAchievement("wild_streak");
    }

    public void OnUnoCalledSuccessfully()
    {
        // Directly unlock achievement when UNO is called successfully
        UnlockAchievement("uno_master");
    }

    public void ResetGameStats()
    {
        wildCardsPlayed = 0;
        // No longer need to reset calledUnoSuccessfully - removed unused field
    }

    void SaveAchievements()
    {
        foreach (var achievement in achievements)
        {
            PlayerPrefs.SetInt("Achievement_" + achievement.id, achievement.isUnlocked ? 1 : 0);
        }
        PlayerPrefs.Save();
    }

    void LoadAchievements()
    {
        foreach (var achievement in achievements)
        {
            achievement.isUnlocked = PlayerPrefs.GetInt("Achievement_" + achievement.id, 0) == 1;
        }
    }

    void SaveStats()
    {
        PlayerPrefs.SetInt("GamesWon", gamesWon);
        PlayerPrefs.SetInt("GamesLost", gamesLost);
        PlayerPrefs.SetFloat("FastestWin", fastestWinTime);
        PlayerPrefs.Save();
    }

    void LoadStats()
    {
        gamesWon = PlayerPrefs.GetInt("GamesWon", 0);
        gamesLost = PlayerPrefs.GetInt("GamesLost", 0);
        fastestWinTime = PlayerPrefs.GetFloat("FastestWin", float.MaxValue);
    }

    public List<Achievement> GetAllAchievements()
    {
        return achievements;
    }

    public int GetUnlockedCount()
    {
        return achievements.FindAll(a => a.isUnlocked).Count;
    }

    public int GetTotalCount()
    {
        return achievements.Count;
    }

    public int GetGamesWon()
    {
        return gamesWon;
    }

    public int GetGamesLost()
    {
        return gamesLost;
    }
}
