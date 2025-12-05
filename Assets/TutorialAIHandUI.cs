using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialAIHandUI : MonoBehaviour
{
    public static TutorialAIHandUI Instance;

    [Header("AI Card Count Display")]
    public TextMeshProUGUI aiCardCountText;
    public GameObject aiCardCountPanel;

    [Header("Call UNO on AI Button")]
    public Button callUnoOnAIButton;
    public float callUnoTimeWindow = 3f; // Player has 3 seconds to catch AI

    [Header("AI UNO Settings")]
    [Range(0f, 100f)]
    public float aiForgetUnoChance = 20f; // 20% chance AI "forgets" to call UNO (makes it fair)

    private bool aiHasCalledUno = false;
    private bool aiShouldHaveCalledUno = false;
    private float timeSinceAIReached1Card = 0f;
    private bool callUnoWindowActive = false;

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
        // Setup button listener
        if (callUnoOnAIButton != null)
        {
            callUnoOnAIButton.onClick.AddListener(OnCallUnoOnAI);
            callUnoOnAIButton.gameObject.SetActive(false);
        }

        UpdateAICardCount(0);
    }

    void Update()
    {
        // Handle the time window for calling UNO on AI
        if (callUnoWindowActive)
        {
            timeSinceAIReached1Card += Time.deltaTime;

            if (timeSinceAIReached1Card >= callUnoTimeWindow)
            {
                // Time's up! AI gets away with not calling UNO
                CloseCallUnoWindow();
            }
        }
    }

    /// <summary>
    /// Update the displayed AI card count
    /// </summary>
    public void UpdateAICardCount(int cardCount)
    {
        if (aiCardCountText != null)
        {
            aiCardCountText.text = $"AI Cards: {cardCount}";
        }

        // Check if AI should call UNO (has exactly 1 card)
        if (cardCount == 1)
        {
            OnAIReachedOneCard();
        }
        else if (cardCount != 1)
        {
            // AI has more than 1 card, reset flags
            aiHasCalledUno = false;
            aiShouldHaveCalledUno = false;
            CloseCallUnoWindow();
        }
    }

    /// <summary>
    /// Called when AI plays a card and ends up with 1 card
    /// </summary>
    private void OnAIReachedOneCard()
    {
        if (aiHasCalledUno) return; // Already called UNO
        if (aiShouldHaveCalledUno) return; // Already triggered this check

        aiShouldHaveCalledUno = true;

        // Decide if AI "forgets" to call UNO (to make it fair for player)
        float roll = Random.Range(0f, 100f);

        if (roll < aiForgetUnoChance)
        {
            // AI "forgot" to call UNO! Player can catch them
            Debug.Log($"AI forgot to call UNO! (rolled {roll:F1} < {aiForgetUnoChance})");
            OpenCallUnoWindow();
        }
        else
        {
            // AI successfully calls UNO
            Debug.Log($"AI called UNO! (rolled {roll:F1} >= {aiForgetUnoChance})");
            aiHasCalledUno = true;

            // Show a message to player
            if (aiCardCountText != null)
            {
                StartCoroutine(ShowAIUnoMessage());
            }
        }
    }

    /// <summary>
    /// Open the "Call UNO on AI" button window
    /// </summary>
    private void OpenCallUnoWindow()
    {
        if (callUnoOnAIButton != null)
        {
            callUnoOnAIButton.gameObject.SetActive(true);
            callUnoWindowActive = true;
            timeSinceAIReached1Card = 0f;
            Debug.Log($"Player has {callUnoTimeWindow} seconds to call UNO on AI!");
        }
    }

    /// <summary>
    /// Close the "Call UNO on AI" button window
    /// </summary>
    private void CloseCallUnoWindow()
    {
        if (callUnoOnAIButton != null)
        {
            callUnoOnAIButton.gameObject.SetActive(false);
        }
        callUnoWindowActive = false;
        timeSinceAIReached1Card = 0f;
    }

    /// <summary>
    /// Player clicked "Call UNO on AI" button
    /// </summary>
    private void OnCallUnoOnAI()
    {
        TutorialGameController controller = TutorialGameController.Instance;
        if (controller == null) return;

        Player ai = controller.ai;
        if (ai == null) return;

        // Check if AI actually has 1 card and didn't call UNO
        if (ai.Hand.Count == 1 && !aiHasCalledUno)
        {
            Debug.Log("SUCCESS! Player caught AI not calling UNO!");
            Debug.Log("AI draws 1 penalty card!");

            // AI draws a penalty card
            if (DeckManager.Instance.deck.Count == 0)
            {
                controller.ReshuffleDiscardIntoDeck();
            }

            ai.DrawCard(DeckManager.Instance.deck, 1);
            UpdateAICardCount(ai.Hand.Count);

            // Show success message
            if (aiCardCountText != null)
            {
                StartCoroutine(ShowCaughtAIMessage());
            }

            // Track achievement
            if (AchievementManager.Instance != null)
            {
                // Could add a new achievement: "UNO Police" - Caught AI not calling UNO
            }

            CloseCallUnoWindow();
        }
        else
        {
            Debug.Log("FAILED! AI either called UNO or doesn't have 1 card");
            CloseCallUnoWindow();
        }
    }

    /// <summary>
    /// Show "AI called UNO!" message briefly
    /// </summary>
    private System.Collections.IEnumerator ShowAIUnoMessage()
    {
        string originalText = aiCardCountText.text;
        aiCardCountText.text = "AI: UNO!";
        aiCardCountText.color = Color.red;

        yield return new WaitForSeconds(2f);

        // Restore original text
        GameController controller = GameController.Instance;
        if (controller != null && controller.ai != null)
        {
            UpdateAICardCount(controller.ai.Hand.Count);
        }
        aiCardCountText.color = Color.white;
    }

    /// <summary>
    /// Show "You caught the AI!" message briefly
    /// </summary>
    private System.Collections.IEnumerator ShowCaughtAIMessage()
    {
        string originalText = aiCardCountText.text;
        aiCardCountText.text = "AI CAUGHT! +1 Card";
        aiCardCountText.color = Color.green;

        yield return new WaitForSeconds(2f);

        // Restore original text
        GameController controller = GameController.Instance;
        if (controller != null && controller.ai != null)
        {
            UpdateAICardCount(controller.ai.Hand.Count);
        }
        aiCardCountText.color = Color.white;
    }

    /// <summary>
    /// Reset AI UNO flags (call when AI draws cards or plays multiple cards)
    /// </summary>
    public void ResetAIUnoFlag()
    {
        aiHasCalledUno = false;
        aiShouldHaveCalledUno = false;
        CloseCallUnoWindow();
    }

    /// <summary>
    /// Force AI to call UNO (for testing or special cases)
    /// </summary>
    public void ForceAICallUno()
    {
        aiHasCalledUno = true;
        Debug.Log("AI called UNO!");
    }
}
