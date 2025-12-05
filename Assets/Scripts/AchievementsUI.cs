using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Displays unlocked achievements in a menu
/// Earns: Achievements Menu (5 points!)
/// </summary>
public class AchievementsUI : MonoBehaviour
{
    public static AchievementsUI Instance;

    [Header("UI References")]
    public GameObject achievementsPanel;
    public Transform achievementsContainer; // Parent for achievement items
    public GameObject achievementItemPrefab; // Prefab for individual achievement display

    [Header("Simple Display (if no prefab)")]
    public TextMeshProUGUI achievementsText; // Simple text display if no fancy UI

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
        
        // Make sure AchievementManager exists
        if (AchievementManager.Instance == null)
        {
            Debug.LogWarning("[AchievementsUI] AchievementManager not found! Creating one...");
            GameObject achievementManagerObj = new GameObject("AchievementManager");
            achievementManagerObj.AddComponent<AchievementManager>();
        }
    }

    void Start()
    {
        Debug.Log($"[AchievementsUI] Start - Panel: {(achievementsPanel != null ? "Found" : "NULL")}, Text: {(achievementsText != null ? "Found" : "NULL")}");
        if (achievementsPanel != null)
        {
            achievementsPanel.SetActive(false);
            Debug.Log("[AchievementsUI] Panel hidden at start");
        }
    }

    public void ShowAchievements()
    {
        Debug.Log("[AchievementsUI] ShowAchievements called!");
        Debug.Log($"[AchievementsUI] Panel null? {achievementsPanel == null}, Text null? {achievementsText == null}");
        Debug.Log($"[AchievementsUI] AchievementManager.Instance null? {AchievementManager.Instance == null}");
        
        if (achievementsPanel != null)
        {
            achievementsPanel.SetActive(true);
            Debug.Log($"[AchievementsUI] ✓ Panel activated! Active: {achievementsPanel.activeSelf}");
            
            // Force panel to front
            achievementsPanel.transform.SetAsLastSibling();
            
            UpdateAchievementsDisplay();
        }
        else
        {
            Debug.LogError("[AchievementsUI] Panel is NULL! Check Inspector assignments.");
        }
    }

    public void HideAchievements()
    {
        Debug.Log("==================");
        Debug.Log("[AchievementsUI] HideAchievements called!");
        Debug.Log("==================");
        if (achievementsPanel != null)
        {
            achievementsPanel.SetActive(false);
            Debug.Log("[AchievementsUI] ✓ Panel hidden");
        }
        else
        {
            Debug.LogError("[AchievementsUI] Cannot hide - panel is NULL!");
        }
    }

    public void CloseAchievements()
    {
        Debug.Log("==================");
        Debug.Log("[AchievementsUI] CloseAchievements called!");
        Debug.Log("==================");
        HideAchievements();
    }

    public void ToggleAchievements()
    {
        if (achievementsPanel != null)
        {
            bool isActive = !achievementsPanel.activeSelf;
            achievementsPanel.SetActive(isActive);
            if (isActive)
                UpdateAchievementsDisplay();
        }
    }

    void UpdateAchievementsDisplay()
    {
        Debug.Log("[AchievementsUI] UpdateAchievementsDisplay called");
        
        if (AchievementManager.Instance == null)
        {
            Debug.LogError("[AchievementsUI] AchievementManager.Instance is NULL!");
            return;
        }

        // Simple text display
        if (achievementsText != null)
        {
            Debug.Log($"[AchievementsUI] Building achievements list... Total achievements: {AchievementManager.Instance.achievements.Count}");
            
            if (AchievementManager.Instance.achievements.Count == 0)
            {
                achievementsText.text = "<b>=== ACHIEVEMENTS ===</b>\n\nNo achievements available yet.\nPlay the game to unlock achievements!";
                Debug.LogWarning("[AchievementsUI] No achievements found in AchievementManager!");
                return;
            }
            
            string achievementsList = "<b>=== ACHIEVEMENTS ===</b>\n\n";
            int unlockedCount = 0;

            foreach (var achievement in AchievementManager.Instance.achievements)
            {
                string status = achievement.isUnlocked ? "UNLOCKED" : "LOCKED";
                string color = achievement.isUnlocked ? "#00FF00" : "#888888";
                
                achievementsList += $"<color={color}>[{status}] {achievement.title}</color>\n";
                achievementsList += $"<color={color}><size=12><i>{achievement.description}</i></size></color>\n\n";

                if (achievement.isUnlocked)
                    unlockedCount++;
            }

            achievementsList += $"\n<b>Unlocked: {unlockedCount}/{AchievementManager.Instance.achievements.Count}</b>";
            achievementsText.text = achievementsList;
            Debug.Log($"[AchievementsUI] ✓ Achievements text updated! Unlocked: {unlockedCount}/{AchievementManager.Instance.achievements.Count}");
            Debug.Log($"[AchievementsUI] Text content preview: {achievementsList.Substring(0, Mathf.Min(100, achievementsList.Length))}...");
        }
        else
        {
            Debug.LogError("[AchievementsUI] achievementsText is NULL!");
        }

        // Fancy prefab display (if you want to create individual achievement cards)
        if (achievementItemPrefab != null && achievementsContainer != null)
        {
            // Clear existing items
            foreach (Transform child in achievementsContainer)
            {
                Destroy(child.gameObject);
            }

            // Create new items
            foreach (var achievement in AchievementManager.Instance.achievements)
            {
                GameObject item = Instantiate(achievementItemPrefab, achievementsContainer);
                
                // Find components in prefab
                TextMeshProUGUI titleText = item.transform.Find("Title")?.GetComponent<TextMeshProUGUI>();
                TextMeshProUGUI descText = item.transform.Find("Description")?.GetComponent<TextMeshProUGUI>();
                Image icon = item.transform.Find("Icon")?.GetComponent<Image>();

                if (titleText != null)
                    titleText.text = achievement.title;
                
                if (descText != null)
                    descText.text = achievement.description;

                if (icon != null)
                {
                    // Gray out locked achievements
                    icon.color = achievement.isUnlocked ? Color.white : new Color(0.3f, 0.3f, 0.3f);
                }
            }
        }
    }
}
