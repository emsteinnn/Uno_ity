using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class AchievementMenuUI : MonoBehaviour
{
    public static AchievementMenuUI Instance;

    [Header("Achievement Menu")]
    public GameObject achievementMenuPanel;
    public Transform achievementListContainer;
    public GameObject achievementItemPrefab;

    [Header("Stats Display")]
    public TextMeshProUGUI statsText;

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
        if (achievementMenuPanel != null)
            achievementMenuPanel.SetActive(false);
    }

    public void ShowAchievementMenu()
    {
        if (achievementMenuPanel == null) return;

        achievementMenuPanel.SetActive(true);
        RefreshAchievementList();
        UpdateStats();
    }

    public void HideAchievementMenu()
    {
        if (achievementMenuPanel != null)
            achievementMenuPanel.SetActive(false);
    }

    void RefreshAchievementList()
    {
        if (AchievementManager.Instance == null || achievementListContainer == null)
            return;

        // Clear existing items
        foreach (Transform child in achievementListContainer)
        {
            Destroy(child.gameObject);
        }

        // Get all achievements
        List<Achievement> achievements = AchievementManager.Instance.GetAllAchievements();

        // Create UI for each achievement
        foreach (Achievement achievement in achievements)
        {
            GameObject item = CreateAchievementItem(achievement);
            if (item != null)
                item.transform.SetParent(achievementListContainer, false);
        }
    }

    GameObject CreateAchievementItem(Achievement achievement)
    {
        if (achievementItemPrefab != null)
        {
            GameObject item = Instantiate(achievementItemPrefab);
            
            // Find and set text components
            TextMeshProUGUI[] texts = item.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length >= 2)
            {
                texts[0].text = achievement.title;
                texts[1].text = achievement.description;
            }

            // Set icon if available
            Image icon = item.GetComponentInChildren<Image>();
            if (icon != null && achievement.icon != null)
            {
                icon.sprite = achievement.icon;
            }

            // Change appearance based on unlock status
            if (!achievement.isUnlocked)
            {
                // Make locked achievements appear grayed out
                foreach (var text in texts)
                {
                    text.color = new Color(0.5f, 0.5f, 0.5f);
                }
                if (icon != null)
                {
                    icon.color = new Color(0.3f, 0.3f, 0.3f);
                }
            }

            return item;
        }
        else
        {
            // Simple text fallback if no prefab
            GameObject item = new GameObject("AchievementItem");
            TextMeshProUGUI text = item.AddComponent<TextMeshProUGUI>();
            text.text = $"{(achievement.isUnlocked ? "✓" : "🔒")} {achievement.title}\n{achievement.description}";
            text.fontSize = 18;
            text.color = achievement.isUnlocked ? Color.white : Color.gray;
            return item;
        }
    }

    void UpdateStats()
    {
        if (statsText == null || AchievementManager.Instance == null)
            return;

        int unlocked = AchievementManager.Instance.GetUnlockedCount();
        int total = AchievementManager.Instance.GetTotalCount();
        int wins = AchievementManager.Instance.GetGamesWon();
        int losses = AchievementManager.Instance.GetGamesLost();

        statsText.text = $"Achievements: {unlocked}/{total}\n" +
                        $"Games Won: {wins}\n" +
                        $"Games Lost: {losses}\n" +
                        $"Win Rate: {(wins + losses > 0 ? (wins * 100f / (wins + losses)).ToString("F1") : "0")}%";
    }
}
