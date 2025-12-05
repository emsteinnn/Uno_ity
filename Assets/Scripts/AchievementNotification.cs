using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class AchievementNotification : MonoBehaviour
{
    public static AchievementNotification Instance;

    [Header("Notification UI")]
    public GameObject notificationPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public Image iconImage;
    public float displayDuration = 3f;

    private Queue<Achievement> achievementQueue = new Queue<Achievement>();
    private bool isShowing = false;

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

        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    public void Show(Achievement achievement)
    {
        achievementQueue.Enqueue(achievement);
        
        if (!isShowing)
            StartCoroutine(ShowNextAchievement());
    }

    IEnumerator ShowNextAchievement()
    {
        while (achievementQueue.Count > 0)
        {
            isShowing = true;
            Achievement achievement = achievementQueue.Dequeue();

            // Update UI
            if (titleText != null)
                titleText.text = achievement.title;
            
            if (descriptionText != null)
                descriptionText.text = achievement.description;
            
            if (iconImage != null && achievement.icon != null)
                iconImage.sprite = achievement.icon;

            // Show notification
            if (notificationPanel != null)
                notificationPanel.SetActive(true);

            // Wait
            yield return new WaitForSeconds(displayDuration);

            // Hide notification
            if (notificationPanel != null)
                notificationPanel.SetActive(false);

            yield return new WaitForSeconds(0.5f); // Short delay between notifications
        }

        isShowing = false;
    }
}
