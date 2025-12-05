using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;
    public Player player;
    public Player ai;
    public List<Card> discard = new List<Card>();
    public bool playerTurn = true;

    [Header("Tutorial Mode")]
    public bool tutorialMode = false;

    [Header("Tutorial Navigation")]
    [SerializeField] private GameObject gameCanvas;
    [SerializeField] private GameObject tutorialCanvas;
    [SerializeField] private MainMenu_Controller panelController; // This script contains your goToPage() method
    // Achievement tracking
    private float gameStartTime;
    private bool playerDrewCards = false;
    private int playerMaxCards = 7;
    private int wildCardsPlayedThisGame = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Tutorial")
        {
            tutorialMode = true;
            Debug.Log("Tutorial mode activated.");
        }

        gameStartTime = Time.time;
        
        // Music is now handled automatically by AudioManager based on scene name
        
        // Load saved progress
        if (SaveLoadManager.Instance != null)
        {
            SaveLoadManager.Instance.LoadGameStats();
        }
        
        // Reset achievement tracking for this game
        if (AchievementManager.Instance != null)
            AchievementManager.Instance.ResetGameStats();
        
        // Start data collection
        if (GameDataCollector.Instance != null)
        {
            string playerName = PlayerPrefs.GetString("PlayerName", "Player");
            string playerGrade = PlayerPrefs.GetString("PlayerGrade", "Unknown");
            
            // Get player's decision tree choices from AI training
            string decisionTree = "";
            if (PlayerTrainingData.Instance != null && PlayerTrainingData.Instance.choices.Count > 0)
            {
                decisionTree = "Player AI Choices: ";
                foreach (var choice in PlayerTrainingData.Instance.choices)
                {
                    string answer = choice.preferFirstOption ? "Option1" : "Option2";
                    decisionTree += $"{choice.id}={answer}; ";
                }
            }
            
            GameDataCollector.Instance.StartNewSession(playerName, playerGrade, decisionTree);
        }
        
        DeckManager.Instance.SetupDeck();
        player = new Player("Player");
        ai = new Player("AI", true);

        for (int i = 0; i < 7; i++)
        {
            player.DrawCard(DeckManager.Instance.deck);
            ai.DrawCard(DeckManager.Instance.deck);
        }

        // Draw starting card - make sure it's not a Wild or Wild Draw Four
        Card startingCard = DeckManager.Instance.DrawCard();
        while (startingCard.Type == CardType.Wild || startingCard.Type == CardType.WildDrawFour)
        {
            // Put wild card back at bottom of deck
            DeckManager.Instance.deck.Add(startingCard);
            // Draw a new card
            startingCard = DeckManager.Instance.DrawCard();
            Debug.Log("Rerolling starting card - can't start with Wild cards");
        }
        
        discard.Add(startingCard);
        Debug.Log($"Starting card: {TopCard()}");

        // Update player's hand UI
        if (PlayerHandUI.Instance != null)
            PlayerHandUI.Instance.UpdateHandDisplay(player);

        // Update AI card count display
        if (AIHandUI.Instance != null)
            AIHandUI.Instance.UpdateAICardCount(ai.Hand.Count);

        // Show game start indicator
        if (TurnIndicatorUI.Instance != null)
        {
            TurnIndicatorUI.Instance.ShowGameStart();
        }
        
        // Show welcome dialogue after a brief delay to ensure UI is ready
        if (DialogueUI.Instance != null)
        {
            StartCoroutine(ShowWelcomeDialogue());
        }
        else
        {
            Debug.LogError("❌ DialogueUI.Instance is NULL! Make sure DialogueUI GameObject exists in the scene.");
        }

        StartCoroutine(GameLoop());
    }
    
    IEnumerator ShowWelcomeDialogue()
    {
        yield return new WaitForSeconds(0.1f); // Small delay to ensure UI is initialized
        Debug.Log($"Trying to show dialogue... DialogueUI.Instance is {(DialogueUI.Instance == null ? "NULL" : "FOUND")}");
        if (DialogueUI.Instance != null)
        {
            DialogueUI.Instance.ShowDialogue("Welcome to UNO-ITY! Match colors or numbers to win!", 4f);
        }
    }

    Card TopCard() => discard.Last();

    public void EndGame(Player winner)
    {
        Debug.Log($"==================");
        Debug.Log($"GAME OVER!");
        Debug.Log($"{winner.Name} WINS!");
        Debug.Log($"==================");

        // Stop any running UNO window coroutines
        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.StopAllUnoWindows();
        }

        // Stop the timer when game ends
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.StopTimer();
            Debug.Log("Timer stopped.");
        }

        // Play win/lose sound
        if (AudioManager.Instance != null)
        {
            if (winner.IsAI)
                AudioManager.Instance.PlayLoseSound();
            else
                AudioManager.Instance.PlayWinSound();
        }
        
        // Play win celebration particles if player wins
        if (!winner.IsAI && ParticleEffectsManager.Instance != null)
        {
            ParticleEffectsManager.Instance.PlayWinEffect();
        }

        // Track achievements
        if (AchievementManager.Instance != null && !winner.IsAI)
        {
            float gameTime = Time.time - gameStartTime;
            AchievementManager.Instance.OnGameWon(gameTime, playerDrewCards, playerMaxCards);
        }
        else if (AchievementManager.Instance != null && winner.IsAI)
        {
            AchievementManager.Instance.OnGameLost();
        }

        // Save game data
        if (GameDataCollector.Instance != null)
        {
            string endReason = "Cards Depleted"; // Default
            GameDataCollector.Instance.EndSession(player, ai, !winner.IsAI, endReason);
        }
        
        // Save game progress (achievements, stats)
        if (SaveLoadManager.Instance != null)
        {
            SaveLoadManager.Instance.SaveGameStats();
        }
        
        if (tutorialMode && player.Hand.Count == 0)
        {
            HandleTutorialWin();
         
        }
        // Stop the game loop
        StopAllCoroutines();

        // Disable player controls
        if (PlayerHandUI.Instance != null)
        {
            PlayerHandUI.Instance.DisableAllControls();
        }

        // Show win or lose screen
        if (GameEndUI.Instance != null)
        {
            if (winner.IsAI)
            {
                // AI won - show lose screen to player
                GameEndUI.Instance.ShowLoseScreen();
            }
            else
            {
                // Player won - show win screen
                GameEndUI.Instance.ShowWinScreen();
            }
        }
        else
        {
            Debug.LogWarning("GameEndUI.Instance is null! Make sure GameEndUI is in the scene.");
        }
    }

    public void ReshuffleDiscardIntoDeck()
    {
        if (discard.Count <= 1)
        {
            Debug.LogWarning("Not enough cards to reshuffle!");
            return;
        }

        // Keep the top card on the discard pile
        Card topCard = discard.Last();
        discard.RemoveAt(discard.Count - 1);

        // Move all other discard cards back to deck
        Debug.Log($"Reshuffling {discard.Count} cards from discard pile into deck...");
        DeckManager.Instance.deck.AddRange(discard);
        discard.Clear();
        discard.Add(topCard);

        // Shuffle the deck
        DeckManager.Instance.Shuffle();
        Debug.Log($"Deck now has {DeckManager.Instance.deck.Count} cards.");
    }

    IEnumerator GameLoop()
    {
        if (tutorialMode && player.Hand.Count == 0)
        {
            HandleTutorialWin();
            yield break;
        }

        while (true)
        {
            if (player.Hand.Count == 0 || ai.Hand.Count == 0) break;

            if (playerTurn)
            {
                Debug.Log("Your turn!");
                
                // Record turn start
                if (GameDataCollector.Instance != null)
                    GameDataCollector.Instance.RecordTurnStart(true);
                
                // Show player turn indicator
                if (TurnIndicatorUI.Instance != null)
                {
                    TurnIndicatorUI.Instance.ShowPlayerTurn();
                }
                
                // Update player hand UI
                if (PlayerHandUI.Instance != null)
                    PlayerHandUI.Instance.UpdateHandDisplay(player);
                
                // Wait for player to make a move (click card or draw button)
                yield return new WaitUntil(() => !playerTurn);
            }
            else
            {
                Debug.Log("AI's turn...");
                
                // Show AI turn indicator
                if (TurnIndicatorUI.Instance != null)
                {
                    TurnIndicatorUI.Instance.ShowAITurn();
                }
                
                ai.ShowHand();
                
                // Record turn start
                if (GameDataCollector.Instance != null)
                    GameDataCollector.Instance.RecordTurnStart(false);
                
                // Use difficulty-based thinking time
                float thinkingTime = 1f;
                if (DifficultyManager.Instance != null)
                    thinkingTime = DifficultyManager.Instance.GetAIThinkingTime();
                
                yield return new WaitForSeconds(thinkingTime);
                Card aiCard = null;
                if(tutorialMode)
                {
                    aiCard = TutorialAIManager.Instance.ChooseCard(ai, TopCard());
                }
                else
                {
                    aiCard = AI_ManagerTrained.Instance.ChooseCard(ai, TopCard());
                }
               
                if (aiCard != null)
                {
                    // Record AI decision
                    if (GameDataCollector.Instance != null)
                        GameDataCollector.Instance.RecordAIDecision(TopCard(), ai, aiCard, "AI Played Card");
                    
                    PlayCard(ai, aiCard);
                    // PlayCard() sets playerTurn based on card type
                    // Don't override it here!
                }
                else
                {
                    // Check if deck is empty before AI draws
                    if (DeckManager.Instance.deck.Count == 0)
                    {
                        ReshuffleDiscardIntoDeck();
                    }
                    
                    ai.DrawCard(DeckManager.Instance.deck);
                    Debug.Log("AI drew a card.");
                    
                    // Record AI drew card
                    if (GameDataCollector.Instance != null)
                    {
                        GameDataCollector.Instance.RecordAIDecision(TopCard(), ai, null, "No Match - Drew Card");
                        GameDataCollector.Instance.RecordCardsDrawn(false, 1); // AI drew 1 card
                    }
                    
                    // Reset AI UNO flag when it draws
                    if (AIHandUI.Instance != null)
                        AIHandUI.Instance.ResetAIUnoFlag();
                    
                    // After drawing, switch to player's turn
                    playerTurn = true;
                }
                
                // Record turn end for AI
                if (GameDataCollector.Instance != null)
                    GameDataCollector.Instance.RecordTurnEnd(false);
                
                // Update AI card count display after AI's turn
                if (AIHandUI.Instance != null)
                    AIHandUI.Instance.UpdateAICardCount(ai.Hand.Count);
            }

            // Use the new StartUnoWindow method that prevents duplicates
            if (player.Hand.Count == 1) TurnManager.Instance.StartUnoWindow(player);
            if (ai.Hand.Count == 1) TurnManager.Instance.StartUnoWindow(ai);

            yield return new WaitForSeconds(0.5f);
        }

        // This should rarely be reached now since EndGame() stops coroutines
        if (player.Hand.Count == 0)
            EndGame(player);
        else if (ai.Hand.Count == 0)
            EndGame(ai);
    }

    public void PlayCard(Player p, Card card)
    {
        p.Hand.Remove(card);
        discard.Add(card);

        Debug.Log($"{p.Name} played {card}");
        discardPile.Instance.UpdateDiscardVisual();
        
        // Play particle effect when card is played
        if (ParticleEffectsManager.Instance != null)
        {
            ParticleEffectsManager.Instance.PlayCardEffect(Vector3.zero);
        }
        
        // Record card played for data collection
        if (GameDataCollector.Instance != null)
        {
            GameDataCollector.Instance.RecordCardPlayed(!p.IsAI); // true if player, false if AI
        }

        // Play appropriate sound effect
        if (AudioManager.Instance != null)
        {
            if (card.Type == CardType.Wild || card.Type == CardType.WildDrawFour)
                AudioManager.Instance.PlayWildCardSound();
            else if (card.Type == CardType.Skip || card.Type == CardType.Reverse)
                AudioManager.Instance.PlaySkipReverseSound();
            else
                AudioManager.Instance.PlayCardSound();
        }

        // Record special card for data collection
        if (GameDataCollector.Instance != null)
        {
            if (card.Type == CardType.Wild || card.Type == CardType.WildDrawFour || 
                card.Type == CardType.DrawTwo || card.Type == CardType.Skip || 
                card.Type == CardType.Reverse)
            {
                GameDataCollector.Instance.RecordSpecialCard(card.Type);
            }
        }

        // Track achievements for player
        if (!p.IsAI)
        {
            // Track wild cards
            if (card.Type == CardType.Wild || card.Type == CardType.WildDrawFour)
            {
                wildCardsPlayedThisGame++;
                if (AchievementManager.Instance != null)
                    AchievementManager.Instance.OnWildCardPlayed();
            }

            // Track max cards held
            if (p.Hand.Count > playerMaxCards)
                playerMaxCards = p.Hand.Count;
        }

        // Check for win immediately after playing card (BEFORE applying effects)
        // This prevents +2/+4 cards from forcing the winner to draw cards
        if (p.Hand.Count == 0)
        {
            Debug.Log($"{p.Name} wins by playing their last card!");
            EndGame(p);
            return;
        }

        // Handle card effects
        if (card.Type == CardType.Reverse)
        {
            Debug.Log($"{p.Name} played Reverse - goes again (2-player rule)!");
            playerTurn = !p.IsAI; // same player goes again (invert because playerTurn=true means player, false means AI)
        }
        else if (card.Type == CardType.Skip)
        {
            Debug.Log($"{p.Name} skipped opponent's turn!");
            playerTurn = !p.IsAI; // same player goes again (they skip opponent)
        }
        else if (card.Type == CardType.DrawTwo)
        {
            Debug.Log($"{p.Name} forces opponent to draw 2 cards and lose turn!");
            
            // Check if we need to reshuffle before drawing
            if (DeckManager.Instance.deck.Count < 2)
            {
                ReshuffleDiscardIntoDeck();
            }
            
            if (p.IsAI)
            {
                player.DrawCard(DeckManager.Instance.deck, 2);
                // Record player drew 2 cards
                if (GameDataCollector.Instance != null)
                    GameDataCollector.Instance.RecordCardsDrawn(true, 2);
                // Reset UNO flag since player was forced to draw cards
                if (PlayerHandUI.Instance != null)
                    PlayerHandUI.Instance.ResetUnoFlag();
            }
            else
            {
                ai.DrawCard(DeckManager.Instance.deck, 2);
                // Record AI drew 2 cards
                if (GameDataCollector.Instance != null)
                    GameDataCollector.Instance.RecordCardsDrawn(false, 2);
                // Reset AI UNO flag since AI was forced to draw cards
                if (AIHandUI.Instance != null)
                {
                    AIHandUI.Instance.ResetAIUnoFlag();
                    AIHandUI.Instance.UpdateAICardCount(ai.Hand.Count);
                }
            }
            
            playerTurn = !p.IsAI; // same player goes again after opponent draws
        }
        else if (card.Type == CardType.WildDrawFour)
        {
            Debug.Log($"{p.Name} played Wild Draw Four - opponent draws 4 and loses turn!");
            
            // Check if we need to reshuffle before drawing
            if (DeckManager.Instance.deck.Count < 4)
            {
                ReshuffleDiscardIntoDeck();
            }
            
            if (p.IsAI)
            {
                player.DrawCard(DeckManager.Instance.deck, 4);
                // Record player drew 4 cards
                if (GameDataCollector.Instance != null)
                    GameDataCollector.Instance.RecordCardsDrawn(true, 4);
                // Reset UNO flag since player was forced to draw cards
                if (PlayerHandUI.Instance != null)
                    PlayerHandUI.Instance.ResetUnoFlag();
            }
            else
            {
                ai.DrawCard(DeckManager.Instance.deck, 4);
                // Record AI drew 4 cards
                if (GameDataCollector.Instance != null)
                    GameDataCollector.Instance.RecordCardsDrawn(false, 4);
                // Reset AI UNO flag since AI was forced to draw cards
                if (AIHandUI.Instance != null)
                {
                    AIHandUI.Instance.ResetAIUnoFlag();
                    AIHandUI.Instance.UpdateAICardCount(ai.Hand.Count);
                }
            }
            
            playerTurn = !p.IsAI; // same player goes again after opponent draws (opponent is skipped)
        }
        else
        {
            // For regular Number cards and Wild cards, turn switches to opponent
            // playerTurn = true means player's turn, false means AI's turn
            // If AI just played, switch to player (true). If player played, switch to AI (false)
            playerTurn = p.IsAI; // switch turn to opponent
            Debug.Log($"Turn switches to {(playerTurn ? "Player" : "AI")}");
        }
    }
    public void HandleTutorialWin()
    {
        Debug.Log("Tutorial completed! Forcing player win.");
        if (tutorialCanvas != null) tutorialCanvas.SetActive(true);
        if (panelController != null)
            panelController.goToMenu(8);
        if (gameCanvas != null) gameCanvas.SetActive(false);
        

       
    }

    public void OnPlayerDrewCard()
    {
        playerDrewCards = true;
    }
}
