using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Simple script to close achievements panel - attach directly to Close button
/// </summary>
public class CloseAchievementsButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject achievementsPanel;

    void Start()
    {
        // Auto-connect to button
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(ClosePanel);
            Debug.Log("[CloseAchievementsButton] Button listener added!");
        }
        else
        {
            Debug.LogError("[CloseAchievementsButton] No Button component found!");
        }

        // If panel not assigned, try to find it
        if (achievementsPanel == null)
        {
            achievementsPanel = GameObject.Find("AchievementsPanel");
            if (achievementsPanel != null)
            {
                Debug.Log("[CloseAchievementsButton] Found AchievementsPanel automatically!");
            }
        }
        
        Debug.Log($"[CloseAchievementsButton] Button name: {gameObject.name}, Position: {transform.position}");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("[CloseAchievementsButton] MOUSE OVER BUTTON!");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("[CloseAchievementsButton] Mouse left button");
    }

    public void ClosePanel()
    {
        Debug.Log("===========================================");
        Debug.Log("[CloseAchievementsButton] CLOSE BUTTON CLICKED!");
        Debug.Log("===========================================");
        
        if (achievementsPanel != null)
        {
            achievementsPanel.SetActive(false);
            Debug.Log("[CloseAchievementsButton] Panel hidden!");
        }
        else
        {
            Debug.LogError("[CloseAchievementsButton] achievementsPanel is NULL!");
        }
    }
}
