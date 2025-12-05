using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Simple dialogue system showing welcome message
/// Earns: Dialogue Sequence (1 point!)
/// </summary>
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("✓ DialogueUI Instance created!");
        }
        else
        {
            Destroy(gameObject);
        }
        
        // Hide panel immediately in Awake, before Start
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    void Start()
    {
        Debug.Log($"DialogueUI Start - Panel: {(dialoguePanel != null ? "Found" : "NULL")}, Text: {(dialogueText != null ? "Found" : "NULL")}");
        // Panel already hidden in Awake, no need to hide again
    }

    /// <summary>
    /// Show a dialogue message
    /// </summary>
    public void ShowDialogue(string message, float duration = 3f)
    {
        Debug.Log($"ShowDialogue called! Message: {message}, Panel null? {dialoguePanel == null}, Text null? {dialogueText == null}");
        
        if (dialoguePanel != null && dialogueText != null)
        {
            dialogueText.text = message;
            
            // Force the panel to the front
            dialoguePanel.transform.SetAsLastSibling();
            
            // Make sure it's visible
            CanvasGroup canvasGroup = dialoguePanel.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = false; // Don't block clicks
            }
            
            dialoguePanel.SetActive(true);
            Debug.Log($"✓ Dialogue panel activated! Position: {dialoguePanel.transform.position}, Active: {dialoguePanel.activeSelf}");
            StartCoroutine(HideAfterDelay(duration));
        }
        else
        {
            Debug.LogError("❌ DialogueUI: Panel or Text is NULL! Check Inspector assignments.");
        }
    }

    IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}
