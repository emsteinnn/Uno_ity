using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AIVisualizationUI : MonoBehaviour
{
    public static AIVisualizationUI Instance;

    [Header("AI Status Panel")]
    public GameObject aiStatusPanel;
    public TextMeshProUGUI aiStatusText;
    public Image aiThinkingIcon;

    [Header("Decision Display")]
    public GameObject decisionPanel;
    public TextMeshProUGUI decisionStepText;
    public TextMeshProUGUI decisionReasonText;

    [Header("Card Analysis")]
    public TextMeshProUGUI topCardText;
    public TextMeshProUGUI matchingCardsText;

    [Header("Animation")]
    public bool showThinkingAnimation = true;
    public float thinkingRotateSpeed = 180f;
    public float typewriterSpeed = 0.05f; // Time between each character
    public float stepDelay = 0.8f; // Delay between decision steps

    private bool isThinking = false;
    private System.Collections.IEnumerator currentTypewriterCoroutine;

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
        if (decisionPanel != null)
            decisionPanel.SetActive(false);
    }

    void Update()
    {
        // Rotate thinking icon if AI is thinking
        if (isThinking && aiThinkingIcon != null && showThinkingAnimation)
        {
            aiThinkingIcon.transform.Rotate(0f, 0f, -thinkingRotateSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// Show AI is starting to think
    /// </summary>
    public void ShowAIThinking(Card topCard, int handSize)
    {
        isThinking = true;

        if (aiStatusText != null)
            aiStatusText.text = "AI is analyzing...";

        if (topCardText != null)
            topCardText.text = $"Top Card: {topCard}";

        if (aiThinkingIcon != null)
            aiThinkingIcon.gameObject.SetActive(true);

        if (decisionPanel != null)
            decisionPanel.SetActive(true);

        StartCoroutine(ShowDecisionProcess(topCard, handSize));
    }

    /// <summary>
    /// Visualize the decision-making process step by step with typewriter effect
    /// </summary>
    private System.Collections.IEnumerator ShowDecisionProcess(Card topCard, int handSize)
    {
        // Step 1: Check for matches
        yield return StartCoroutine(TypewriterEffect(decisionStepText, "Step 1: Checking for matching cards..."));
        yield return new WaitForSeconds(stepDelay);

        // Step 2: Evaluate options
        yield return StartCoroutine(TypewriterEffect(decisionStepText, "Step 2: Evaluating best play..."));
        yield return new WaitForSeconds(stepDelay);

        // Step 3: Making decision
        yield return StartCoroutine(TypewriterEffect(decisionStepText, "Step 3: Making decision..."));
        yield return new WaitForSeconds(stepDelay / 2);
    }

    /// <summary>
    /// Typewriter effect for text display
    /// </summary>
    private System.Collections.IEnumerator TypewriterEffect(TextMeshProUGUI textComponent, string fullText)
    {
        if (textComponent == null) yield break;

        textComponent.text = "";
        foreach (char c in fullText)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(typewriterSpeed);
        }
    }

    /// <summary>
    /// Show AI decided to play a card with typewriter effect
    /// </summary>
    public void ShowAIPlayedCard(Card card, string reason)
    {
        isThinking = false;

        if (aiStatusText != null)
            aiStatusText.text = "AI played a card!";

        StartCoroutine(TypewriterEffect(decisionStepText, $"✓ Decision: Play {card}"));
        
        if (decisionReasonText != null)
        {
            StartCoroutine(TypewriterEffect(decisionReasonText, $"Reason: {reason}"));
        }

        if (aiThinkingIcon != null)
            aiThinkingIcon.gameObject.SetActive(false);

        StartCoroutine(HideDecisionAfterDelay(2.5f)); // Longer delay for readability
    }

    /// <summary>
    /// Show AI decided to draw a card with typewriter effect
    /// </summary>
    public void ShowAIDrewCard(string reason)
    {
        isThinking = false;

        if (aiStatusText != null)
            aiStatusText.text = "AI drew a card";

        StartCoroutine(TypewriterEffect(decisionStepText, "✓ Decision: Draw a card"));
        
        if (decisionReasonText != null)
        {
            StartCoroutine(TypewriterEffect(decisionReasonText, $"Reason: {reason}"));
        }

        if (aiThinkingIcon != null)
            aiThinkingIcon.gameObject.SetActive(false);

        StartCoroutine(HideDecisionAfterDelay(1.5f));
    }

    /// <summary>
    /// Show matching cards found
    /// </summary>
    public void ShowMatchingCards(int matchCount)
    {
        if (matchingCardsText != null)
        {
            if (matchCount > 0)
                matchingCardsText.text = $"Found {matchCount} matching card(s)";
            else
                matchingCardsText.text = "No matching cards found";
        }
    }

    /// <summary>
    /// Update the current decision step
    /// </summary>
    private void UpdateDecisionStep(string step)
    {
        if (decisionStepText != null)
            decisionStepText.text = step;
    }

    /// <summary>
    /// Hide decision panel after a delay
    /// </summary>
    private System.Collections.IEnumerator HideDecisionAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (decisionPanel != null)
            decisionPanel.SetActive(false);
    }

    /// <summary>
    /// Show simplified AI status (for cleaner menu)
    /// </summary>
    public void ShowSimpleStatus(string status)
    {
        if (aiStatusText != null)
            aiStatusText.text = status;
    }
}
