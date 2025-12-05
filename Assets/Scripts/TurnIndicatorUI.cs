using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurnIndicatorUI : MonoBehaviour
{
    public static TurnIndicatorUI Instance;

    [Header("Turn Indicator")]
    public GameObject turnIndicatorPanel;
    public TextMeshProUGUI turnText;
    public TextMeshProUGUI instructionText;
    public Image turnBackground;

    [Header("Colors")]
    public Color playerTurnColor = new Color(0.2f, 0.8f, 0.2f); // Green
    public Color aiTurnColor = new Color(0.8f, 0.2f, 0.2f); // Red

    [Header("Animation")]
    public float fadeSpeed = 2f;
    public bool animateTurnChange = true;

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
        if (turnIndicatorPanel != null)
            turnIndicatorPanel.SetActive(true);
    }

    /// <summary>
    /// Show player's turn with instruction
    /// </summary>
    public void ShowPlayerTurn()
    {
        SetTurnDisplay(
            "YOUR TURN",
            "Click a card to play or click DRAW to draw a card",
            playerTurnColor
        );
    }

    /// <summary>
    /// Show AI's turn
    /// </summary>
    public void ShowAITurn()
    {
        SetTurnDisplay(
            "AI'S TURN",
            "AI is thinking...",
            aiTurnColor
        );
    }

    /// <summary>
    /// Show specific instruction (e.g., "Choose a color")
    /// </summary>
    public void ShowInstruction(string instruction)
    {
        if (instructionText != null)
        {
            instructionText.text = instruction;
        }
    }

    /// <summary>
    /// Set the turn display with custom text and color
    /// </summary>
    private void SetTurnDisplay(string turn, string instruction, Color color)
    {
        if (turnText != null)
            turnText.text = turn;

        if (instructionText != null)
            instructionText.text = instruction;

        if (turnBackground != null)
        {
            if (animateTurnChange)
                StartCoroutine(AnimateColorChange(color));
            else
                turnBackground.color = color;
        }
    }

    /// <summary>
    /// Animate color change for smooth transition
    /// </summary>
    private System.Collections.IEnumerator AnimateColorChange(Color targetColor)
    {
        if (turnBackground == null) yield break;

        Color startColor = turnBackground.color;
        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            turnBackground.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }

        turnBackground.color = targetColor;
    }

    /// <summary>
    /// Flash the indicator for attention
    /// </summary>
    public void FlashIndicator()
    {
        StartCoroutine(FlashEffect());
    }

    private System.Collections.IEnumerator FlashEffect()
    {
        if (turnIndicatorPanel == null) yield break;

        for (int i = 0; i < 3; i++)
        {
            turnIndicatorPanel.transform.localScale = Vector3.one * 1.1f;
            yield return new WaitForSeconds(0.1f);
            turnIndicatorPanel.transform.localScale = Vector3.one;
            yield return new WaitForSeconds(0.1f);
        }
    }

    /// <summary>
    /// Update instruction for specific situations
    /// </summary>
    public void UpdateInstruction(string newInstruction)
    {
        if (instructionText != null)
            instructionText.text = newInstruction;
    }

    /// <summary>
    /// Show game start message
    /// </summary>
    public void ShowGameStart()
    {
        SetTurnDisplay(
            "GAME START",
            "Get ready! First to 0 cards wins!",
            Color.yellow
        );
        StartCoroutine(HideAfterDelay(2f));
    }

    private System.Collections.IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        // Don't actually hide, just update to current turn
    }

    /// <summary>
    /// Show when player must call UNO
    /// </summary>
    public void ShowUNOReminder()
    {
        UpdateInstruction("⚠️ You have 1 card! Click UNO button!");
    }

    /// <summary>
    /// Show when choosing wild card color
    /// </summary>
    public void ShowColorChoice()
    {
        UpdateInstruction("Choose a color for your Wild card!");
    }
}
