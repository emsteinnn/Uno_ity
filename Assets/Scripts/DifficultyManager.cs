using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;

    public enum Difficulty
    {
        Easy,
        Normal,
        Hard
    }

    [Header("Current Difficulty")]
    public Difficulty currentDifficulty = Difficulty.Normal;

    [Header("UI References")]
    public TMP_Dropdown difficultyDropdown;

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
            return;
        }
    }

    void Start()
    {
        LoadDifficulty();

        if (difficultyDropdown != null)
        {
            difficultyDropdown.value = (int)currentDifficulty;
            difficultyDropdown.onValueChanged.AddListener(OnDifficultyChanged);
        }
    }

    public void OnDifficultyChanged(int value)
    {
        currentDifficulty = (Difficulty)value;
        SaveDifficulty();
        Debug.Log($"Difficulty changed to: {currentDifficulty}");
    }

    void SaveDifficulty()
    {
        PlayerPrefs.SetInt("Difficulty", (int)currentDifficulty);
        PlayerPrefs.Save();
    }

    void LoadDifficulty()
    {
        currentDifficulty = (Difficulty)PlayerPrefs.GetInt("Difficulty", 1); // Default: Normal
    }

    // AI Speed multipliers
    public float GetAIThinkingTime()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                return 2f; // AI takes 2 seconds (slower)
            case Difficulty.Normal:
                return 1f; // AI takes 1 second
            case Difficulty.Hard:
                return 0.5f; // AI takes 0.5 seconds (faster)
            default:
                return 1f;
        }
    }

    // AI Strategy - for future enhancement
    public bool ShouldAIUseOptimalStrategy()
    {
        // Easy: AI makes more mistakes
        // Normal: AI plays normally
        // Hard: AI always makes optimal plays
        return currentDifficulty == Difficulty.Hard;
    }

    public float GetAIMistakeChance()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                return 0.3f; // 30% chance to make suboptimal play
            case Difficulty.Normal:
                return 0.1f; // 10% chance
            case Difficulty.Hard:
                return 0f; // Never makes mistakes
            default:
                return 0.1f;
        }
    }
    
    public Difficulty GetCurrentDifficulty()
    {
        return currentDifficulty;
    }
}
