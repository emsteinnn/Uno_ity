using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class GameSessionData
{
    // Basic Info
    public string sessionId;
    public string firstName; // NEW: Split from playerName
    public string lastNameInitial; // NEW: Last name initial only
    public string gradeLevel; // RENAMED: More explicit than playerGrade
    public DateTime timestamp;
    
    // Game Outcome
    public bool didPlayerBeatAI; // RENAMED: More explicit than playerWon
    public string winner; // "Player" or "AI"
    public float timeTaken; // RENAMED: More clear than gameDuration
    public string endReason; // "Cards Depleted", "Timer Expired", "Quit"
    
    // Card Stats
    public int playerFinalCardCount;
    public int aiFinalCardCount;
    public int playerMaxCards; // Highest card count during game
    public int aiMaxCards;
    public int playerCardsPlayed;
    public int aiCardsPlayed;
    public int playerCardsDrawn;
    public int aiCardsDrawn;
    
    // Action Stats
    public int wildCardsPlayed;
    public int wildDrawFoursPlayed;
    public int drawTwosPlayed;
    public int skipsPlayed;
    public int reversesPlayed;
    public bool playerCalledUno;
    public bool playerCaughtAI; // Did player catch AI not calling UNO?
    
    // AI Decision Data
    public List<AIDecision> aiDecisions = new List<AIDecision>();
    public string difficultyLevel; // "Easy", "Normal", "Hard"
    
    // Player Decision Tree (NEW)
    public string playerDecisionTree; // JSON or description of player's built AI tree
    
    // Performance Metrics
    public float averagePlayerTurnTime;
    public float averageAITurnTime;
    public int totalTurns;
    
    // Tutorial & Achievements
    public bool tutorialCompleted;
    public List<string> achievementsUnlocked = new List<string>();
}

[System.Serializable]
public class AIDecision
{
    public int turnNumber;
    public string topCard;
    public int aiHandSize;
    public string cardPlayed; // null if drew card
    public string reason; // "Matched Color", "Matched Number", "Used Wild", "No Match - Drew"
    public List<string> availableCards; // What AI had to choose from
}

public class GameDataCollector : MonoBehaviour
{
    public static GameDataCollector Instance;
    
    [Header("Settings")]
    public bool collectData = true;
    public string dataFolderPath = "GameData"; // Folder in project root
    
    // Current session data
    private GameSessionData currentSession;
    private float gameStartTime;
    private int turnCounter = 0;
    private List<float> playerTurnTimes = new List<float>();
    private List<float> aiTurnTimes = new List<float>();
    private float lastTurnTime;
    
    // Track if first game has been collected
    private bool firstGameCollected = false;
    private bool isCollectingData = false;
    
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
    /// Start collecting data for a new game session
    /// </summary>
    public void StartNewSession(string fullName = "Player", string grade = "Unknown", string decisionTree = "")
    {
        if (!collectData) return;
        
        // Only collect data for the FIRST game
        if (firstGameCollected)
        {
            Debug.Log("[Data Collection] First game already collected. Skipping data collection for replay.");
            isCollectingData = false;
            return;
        }
        
        isCollectingData = true;
        
        // Parse name into first name and last initial
        string[] nameParts = fullName.Trim().Split(' ');
        string firstName = nameParts.Length > 0 ? nameParts[0] : "Unknown";
        string lastNameInitial = nameParts.Length > 1 && nameParts[nameParts.Length - 1].Length > 0 
            ? nameParts[nameParts.Length - 1][0].ToString().ToUpper() 
            : "";
        
        currentSession = new GameSessionData
        {
            sessionId = System.Guid.NewGuid().ToString(),
            firstName = firstName,
            lastNameInitial = lastNameInitial,
            gradeLevel = grade,
            timestamp = DateTime.Now,
            difficultyLevel = GetDifficultyLevel(),
            playerDecisionTree = decisionTree,
            tutorialCompleted = PlayerPrefs.GetInt("TutorialCompleted", 0) == 1
        };
        
        gameStartTime = Time.time;
        lastTurnTime = Time.time;
        turnCounter = 0;
        playerTurnTimes.Clear();
        aiTurnTimes.Clear();
        
        Debug.Log($"[Data Collection] Started session: {currentSession.sessionId}");
        Debug.Log($"[Data Collection] Player: {firstName} {lastNameInitial}., Grade: {grade}");
        Debug.Log($"[Data Collection] Decision Tree: {decisionTree}");
        Debug.Log($"[Data Collection] Tutorial Completed: {currentSession.tutorialCompleted}");
    }
    
    /// <summary>
    /// Record an AI decision during gameplay
    /// </summary>
    public void RecordAIDecision(Card topCard, Player ai, Card playedCard, string reason)
    {
        if (!collectData || currentSession == null || !isCollectingData) return;
        
        AIDecision decision = new AIDecision
        {
            turnNumber = turnCounter,
            topCard = topCard != null ? topCard.ToString() : "None",
            aiHandSize = ai.Hand.Count,
            cardPlayed = playedCard != null ? playedCard.ToString() : null,
            reason = reason,
            availableCards = new List<string>()
        };
        
        // Record what cards AI had available
        foreach (var card in ai.Hand)
        {
            decision.availableCards.Add(card.ToString());
        }
        
        currentSession.aiDecisions.Add(decision);
    }
    
    /// <summary>
    /// Record turn timing
    /// </summary>
    public void RecordTurnStart(bool isPlayerTurn)
    {
        if (!isCollectingData) return;
        
        lastTurnTime = Time.time;
        turnCounter++;
    }
    
    public void RecordTurnEnd(bool wasPlayerTurn)
    {
        if (!isCollectingData) return;
        
        float turnDuration = Time.time - lastTurnTime;
        
        if (wasPlayerTurn)
            playerTurnTimes.Add(turnDuration);
        else
            aiTurnTimes.Add(turnDuration);
    }
    
    /// <summary>
    /// Record when player calls UNO
    /// </summary>
    public void RecordUnoCall()
    {
        if (currentSession != null && isCollectingData)
            currentSession.playerCalledUno = true;
    }
    
    /// <summary>
    /// Record when player catches AI not calling UNO
    /// </summary>
    public void RecordAICaught()
    {
        if (currentSession != null && isCollectingData)
            currentSession.playerCaughtAI = true;
    }
    
    /// <summary>
    /// Record when a card is played
    /// </summary>
    public void RecordCardPlayed(bool isPlayer)
    {
        if (currentSession == null || !isCollectingData) return;
        
        if (isPlayer)
            currentSession.playerCardsPlayed++;
        else
            currentSession.aiCardsPlayed++;
    }
    
    /// <summary>
    /// Record when cards are drawn
    /// </summary>
    public void RecordCardsDrawn(bool isPlayer, int count = 1)
    {
        if (currentSession == null || !isCollectingData) return;
        
        if (isPlayer)
            currentSession.playerCardsDrawn += count;
        else
            currentSession.aiCardsDrawn += count;
    }
    
    /// <summary>
    /// Record special card played
    /// </summary>
    public void RecordSpecialCard(CardType cardType)
    {
        if (currentSession == null || !isCollectingData) return;
        
        switch (cardType)
        {
            case CardType.Wild:
                currentSession.wildCardsPlayed++;
                break;
            case CardType.WildDrawFour:
                currentSession.wildDrawFoursPlayed++;
                break;
            case CardType.DrawTwo:
                currentSession.drawTwosPlayed++;
                break;
            case CardType.Skip:
                currentSession.skipsPlayed++;
                break;
            case CardType.Reverse:
                currentSession.reversesPlayed++;
                break;
        }
    }
    
    /// <summary>
    /// End the current session and save data
    /// </summary>
    public void EndSession(Player player, Player ai, bool playerWon, string endReason = "Cards Depleted")
    {
        if (!collectData || currentSession == null || !isCollectingData) return;
        
        // Calculate game duration
        currentSession.timeTaken = Time.time - gameStartTime;
        
        // Record outcome
        currentSession.didPlayerBeatAI = playerWon;
        currentSession.winner = playerWon ? "Player" : "AI";
        currentSession.endReason = endReason;
        
        // Record final card counts
        currentSession.playerFinalCardCount = player.Hand.Count;
        currentSession.aiFinalCardCount = ai.Hand.Count;
        
        // Calculate max cards (would need tracking throughout game)
        currentSession.playerMaxCards = player.Hand.Count; // Simplified - add tracking if needed
        currentSession.aiMaxCards = ai.Hand.Count;
        
        // Calculate average turn times
        currentSession.averagePlayerTurnTime = CalculateAverage(playerTurnTimes);
        currentSession.averageAITurnTime = CalculateAverage(aiTurnTimes);
        currentSession.totalTurns = turnCounter;
        
        // Tutorial status was already set in StartNewSession
        // No need to check PlayerPrefs again here
        
        // Get unlocked achievements
        if (AchievementManager.Instance != null)
        {
            foreach (var achievement in AchievementManager.Instance.achievements)
            {
                if (achievement.isUnlocked)
                    currentSession.achievementsUnlocked.Add(achievement.title);
            }
        }
        
        // Save to file
        SaveSessionToFile();
        
        // Mark that first game has been collected
        firstGameCollected = true;
        isCollectingData = false;
        
        Debug.Log($"[Data Collection] Session ended: {currentSession.sessionId}");
        Debug.Log($"[Data Collection] Result: {currentSession.winner} won in {currentSession.timeTaken:F2}s");
        Debug.Log($"[Data Collection] First game collected. Future replays will NOT be tracked.");
    }
    
    /// <summary>
    /// Save session data to JSON file
    /// </summary>
    private void SaveSessionToFile()
    {
        try
        {
            // Create data folder in persistent data path (works in both Editor and builds)
            string folderPath = Path.Combine(Application.persistentDataPath, dataFolderPath);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                Debug.Log($"[Data Collection] Created folder: {folderPath}");
            }
            
            // Generate filename with timestamp
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string fileName = $"GameSession_{timestamp}_{currentSession.firstName}{currentSession.lastNameInitial}.json";
            string filePath = Path.Combine(folderPath, fileName);
            
            // Convert to JSON with pretty printing
            string json = JsonUtility.ToJson(currentSession, true);
            
            // Write to file
            File.WriteAllText(filePath, json);
            
            Debug.Log($"[Data Collection] Saved to: {filePath}");
            
            // Also append to master log file
            AppendToMasterLog(json);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Data Collection] Failed to save: {e.Message}");
        }
    }
    
    /// <summary>
    /// Append session to a master log file (all sessions in one file)
    /// </summary>
    private void AppendToMasterLog(string json)
    {
        try
        {
            string folderPath = Path.Combine(Application.persistentDataPath, dataFolderPath);
            string masterFile = Path.Combine(folderPath, "MasterLog.txt");
            
            // Append with separator
            string entry = $"\n{'='*80}\n{json}\n";
            File.AppendAllText(masterFile, entry);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Data Collection] Failed to append to master log: {e.Message}");
        }
    }
    
    /// <summary>
    /// Calculate average from list of floats
    /// </summary>
    private float CalculateAverage(List<float> values)
    {
        if (values.Count == 0) return 0f;
        
        float sum = 0f;
        foreach (float value in values)
            sum += value;
        
        return sum / values.Count;
    }
    
    /// <summary>
    /// Get current difficulty level
    /// </summary>
    private string GetDifficultyLevel()
    {
        // Check if player has built their own AI (trained decision tree)
        if (PlayerTrainingData.Instance != null && PlayerTrainingData.Instance.choices.Count > 0)
        {
            // Player built custom AI - describe their choices
            string strategy = "Custom AI: ";
            foreach (var choice in PlayerTrainingData.Instance.choices)
            {
                string answer = choice.preferFirstOption ? "Yes" : "No";
                strategy += $"{choice.id}={answer}, ";
            }
            return strategy.TrimEnd(',', ' ');
        }
        
        // Fallback to DifficultyManager if it exists
        if (DifficultyManager.Instance != null)
        {
            return DifficultyManager.Instance.GetCurrentDifficulty().ToString();
        }
        
        return "Unknown";
    }
    
    /// <summary>
    /// Export all session data to CSV for analysis
    /// </summary>
    public void ExportToCSV()
    {
        // TODO: Could add CSV export functionality for easier analysis in Excel/Google Sheets
        Debug.Log("[Data Collection] CSV export not yet implemented");
    }
}
