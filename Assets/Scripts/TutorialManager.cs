using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    [Header("Tutorial Panels")]
    public GameObject tutorialPanel;
    public TextMeshProUGUI tutorialText;
    public Button nextButton;
    public Button skipButton;
    public TextMeshProUGUI pageIndicator;

    private string[] tutorialPages = new string[]
    {
        // Page 1: Welcome & Goal
        "<size=48><b>Welcome to UNO!</b></size>\n\n<size=28><b>THE GOAL:</b></size>\n<size=24>Be the first player to get rid of ALL your cards!\n\nThe first player to reach <b>0 cards</b> WINS the game.\n\nYou have <b>2 MINUTES</b> to win!</size>",
        
        // Page 2: UI Components
        "<size=40><b>GAME INTERFACE</b></size>\n\n<size=20><b>YOUR HAND:</b> Bottom of screen - your cards\n<b>DRAW BUTTON:</b> Bottom-right - draw a card\n<b>UNO BUTTON:</b> Bottom-center - call UNO!\n<b>DISCARD PILE:</b> Center - card to match\n<b>AI HAND:</b> Top-left - opponent's card count\n<b>TIMER:</b> Top-right - time remaining\n<b>TURN INDICATOR:</b> Top-center - whose turn\n  🟢 GREEN = Your turn\n  🔴 RED = AI's turn</size>",
        
        // Page 3: How to Play
        "<size=40><b>HOW TO PLAY</b></size>\n\n<size=22><b>On Your Turn:</b>\n1. <b>CLICK</b> a card from your hand that matches the discard pile\n2. If you can't play, click the <b>DRAW</b> button\n3. Watch the <b>GREEN</b> turn indicator - it's your turn!\n4. Read the instructions for what to do\n\n<b>Matching Rules:</b>\nCards must match by <b>COLOR</b> or <b>NUMBER/TYPE</b></size>",
        
        // Page 4: Number Cards
        "<size=40><b>NUMBER CARDS (0-9)</b></size>\n\n<size=24><b>🔴 RED  🔵 BLUE  🟢 GREEN  🟡 YELLOW</b></size>\n\n<size=20>These are regular cards with numbers.\n\n<b>How to Play:</b>\nMatch the <b>COLOR</b> OR <b>NUMBER</b>\n\n<b>Example:</b>\n• Discard pile shows Red 5?\n• You can play: <b>Red 7</b> OR <b>Blue 5</b>\n\nThese cards just pass the turn to your opponent.</size>",
        
        // Page 5: Skip Card
        "<size=44><b>⏭️ SKIP CARD</b></size>\n\n<size=26><b>Comes in all 4 colors</b></size>\n\n<size=20><b>What it does:</b>\nYour opponent LOSES their turn!\n\n<b>How to Play:</b>\nMatch by <b>COLOR</b> or <b>TYPE</b> (Skip)\n\n<b>Example:</b>\n• Red Skip matches any Red card\n• Skip matches another Skip card\n\n<b>Result:</b> You go again!</size>",
        
        // Page 6: Reverse Card
        "<size=44><b>🔄 REVERSE CARD</b></size>\n\n<size=26><b>Comes in all 4 colors</b></size>\n\n<size=20><b>What it does:</b>\nReverses turn direction!\nIn 2-player UNO, this means YOU GO AGAIN!\n\n<b>How to Play:</b>\nMatch by <b>COLOR</b> or <b>TYPE</b> (Reverse)\n\n<b>Example:</b>\n• Blue Reverse matches any Blue card\n• Reverse matches another Reverse card\n\n<b>Result:</b> You go again!</size>",
        
        // Page 7: Draw Two Card
        "<size=42><b>+2 DRAW TWO CARD</b></size>\n\n<size=26><b>Comes in all 4 colors</b></size>\n\n<size=20><b>What it does:</b>\nOpponent draws <b>2 cards</b> and LOSES their turn!\n\n<b>How to Play:</b>\nMatch by <b>COLOR</b> or <b>TYPE</b> (Draw Two)\n\n<b>Example:</b>\n• Green Draw Two matches any Green\n• Draw Two matches another Draw Two\n\n<b>Result:</b> Opponent draws 2, you go again!\n\n<b>⚡ Powerful card!</b></size>",
        
        // Page 8: Wild Card
        "<size=46><b>🌈 WILD CARD</b></size>\n\n<size=26><b>NO COLOR - You choose!</b></size>\n\n<size=20><b>What it does:</b>\nCan be played on <b>ANY CARD</b>\nYOU choose the new color!\n\n<b>How to Play:</b>\n1. Click the Wild card\n2. Choose a color: Red, Blue, Green, or Yellow\n3. The game continues with that color\n\n<b>Strategy Tip:</b>\nPick a color you have lots of!\n\n<b>� Very powerful!</b></size>",
        
        // Page 9: Wild Draw Four Card
        "<size=40><b>�🌈+4 WILD DRAW FOUR</b></size>\n\n<size=26><b>NO COLOR - You choose!</b></size>\n\n<size=20><b>What it does:</b>\n• Can be played on <b>ANY CARD</b>\n• Opponent draws <b>4 CARDS</b>\n• Opponent LOSES their turn\n• YOU choose the new color\n\n<b>Result:</b>\nOpponent draws 4, you go again!\n\n<b>🔥 MOST POWERFUL CARD! 🔥</b></size>",
        
        // Page 10: THE UNO BUTTON
        "<size=42><b>⚠️ THE UNO BUTTON</b></size>\n\n<size=20><b>CRITICAL RULE:</b>\nWhen you have <b>exactly 1 card</b> left, you MUST click the <b>UNO BUTTON!</b>\n\n<b>Where is it?</b>\nBottom-center of screen, near your hand\n\n<b>Why is it important?</b>\n• Forget to call UNO = penalties!\n• The turn indicator will remind you\n\n<b>Watch the AI too!</b>\nIf the AI forgets to call UNO, YOU can catch them and make them draw cards!</size>",
        
        // Page 11: Decision Tree & AI
        "<size=38><b>🤖 DECISION TREE & AI</b></size>\n\n<size=18><b>What is a Decision Tree?</b>\nA visual flowchart showing how the AI makes decisions!\n\nThink of it like a <b>ROBOT BRAIN</b> 🤖:\n• The robot looks at the top card\n• Checks all possible moves\n• Picks the best card to play\n\n<b>Why is it important?</b>\n• YOU BUILD the AI's decision tree at the start\n• The AI uses YOUR tree to decide which cards to play\n• Watch the <b>AI text box</b> during its turn to see its thinking!\n\n<b>How it works:</b>\n1. AI checks: \"Can I play this card?\"\n2. Evaluates: \"Is this the best move?\"\n3. Decides: \"I'll play THIS card!\"\n\n<b>The AI learns from patterns, decisions, and predictions!</b></size>",
        
        // Page 12: Timer & Winning
        "<size=40><b>TIMER & WINNING</b></size>\n\n<size=20><b>THE TIMER:</b>\nTop-right corner with BLACK BACKGROUND\n• You have <b>2 MINUTES</b> total\n• Timer turns YELLOW at 30 seconds\n• Timer turns RED at 10 seconds\n• Timer STOPS when someone wins!\n\n<b>3 Ways to Win:</b>\n1. <b>Play your last card</b> → You WIN!\n2. <b>Timer runs out</b> → Fewest cards wins\n3. <b>Opponent quits</b> → You WIN!\n\n<size=28><b>Good luck! Let's play!</b></size></size>"
    };

    private int currentPage = 0;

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
        // Setup button listeners
        if (nextButton != null)
            nextButton.onClick.AddListener(NextPage);
        
        if (skipButton != null)
            skipButton.onClick.AddListener(CloseTutorial);

        // Check if this is the first time playing
        if (!PlayerPrefs.HasKey("TutorialShown"))
        {
            ShowTutorial();
            PlayerPrefs.SetInt("TutorialShown", 1);
            PlayerPrefs.Save();
        }
        else
        {
            if (tutorialPanel != null)
                tutorialPanel.SetActive(false);
        }
    }

    public void ShowTutorial()
    {
        if (tutorialPanel == null) return;

        currentPage = 0;
        tutorialPanel.SetActive(true);
        UpdateTutorialPage();
        
        Debug.Log("Tutorial started");
    }

    void NextPage()
    {
        currentPage++;
        
        if (currentPage >= tutorialPages.Length)
        {
            CloseTutorial();
        }
        else
        {
            UpdateTutorialPage();
        }
    }

    void UpdateTutorialPage()
    {
        if (tutorialText != null)
            tutorialText.text = tutorialPages[currentPage];
        
        if (pageIndicator != null)
            pageIndicator.text = $"{currentPage + 1} / {tutorialPages.Length}";
        
        // Change button text on last page
        if (nextButton != null)
        {
            TextMeshProUGUI buttonText = nextButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = (currentPage == tutorialPages.Length - 1) ? "Start Game!" : "Next";
            }
        }
    }

    public void CloseTutorial()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
        
        Debug.Log("Tutorial closed");
    }

    public void ResetTutorial()
    {
        PlayerPrefs.DeleteKey("TutorialShown");
        PlayerPrefs.Save();
        Debug.Log("Tutorial reset - will show again on next game start");
    }
}
