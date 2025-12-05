using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHandUI : MonoBehaviour
{
    public static PlayerHandUI Instance;

    [Header("UI References")]
    public GameObject cardPrefab;
    public Transform handContainer;
    public Button drawButton;
    public Button unoButton;
    public float cardSpacing = 120f;
    public int maxCardsPerRow = 10;
    public float rowSpacing = 160f;

    private List<GameObject> cardUIObjects = new List<GameObject>();
    private bool hasCalledUno = false;
    private bool isDrawingCard = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Setup button listeners (remove any existing first to prevent duplicates)
        if (drawButton != null)
        {
            drawButton.onClick.RemoveAllListeners();
            drawButton.onClick.AddListener(OnDrawButtonClicked);
        }
        
        if (unoButton != null)
        {
            unoButton.onClick.RemoveAllListeners();
            unoButton.onClick.AddListener(OnUnoButtonClicked);
            unoButton.gameObject.SetActive(false);
        }
    }

    public void UpdateHandDisplay(Player player)
    {
        // Clear existing card UI
        foreach (var cardObj in cardUIObjects)
        {
            Destroy(cardObj);
        }
        cardUIObjects.Clear();

        int cardCount = player.Hand.Count;

        // Create UI for each card in hand with multi-row support
        for (int i = 0; i < cardCount; i++)
        {
            GameObject cardObj = Instantiate(cardPrefab, handContainer);
            CardUI cardUI = cardObj.GetComponent<CardUI>();
            
            if (cardUI != null)
            {
                cardUI.SetupCard(player.Hand[i], true);
            }

            // Calculate row and column for this card
            int row = i / maxCardsPerRow;
            int col = i % maxCardsPerRow;
            int cardsInThisRow = Mathf.Min(maxCardsPerRow, cardCount - (row * maxCardsPerRow));
            
            // Position the card
            RectTransform rt = cardObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                // Center cards in each row
                float rowWidth = (cardsInThisRow - 1) * cardSpacing;
                float startX = -rowWidth / 2f;
                float xPos = startX + (col * cardSpacing);
                float yPos = -row * rowSpacing;
                
                rt.anchoredPosition = new Vector2(xPos, yPos);
            }

            cardUIObjects.Add(cardObj);
        }

        // Show UNO button if player has exactly 1 card AND hasn't called UNO yet
        // IMPORTANT: Don't reset hasCalledUno here! Only reset when player plays a card or draws
        if (unoButton != null)
        {
            bool shouldShow = player.Hand.Count == 1 && !hasCalledUno;
            Debug.Log($"UNO Button: Hand.Count={player.Hand.Count}, hasCalledUno={hasCalledUno}, shouldShow={shouldShow}");
            unoButton.gameObject.SetActive(shouldShow);
        }

        // Update draw button state
        UpdateDrawButtonState();
    }

    public void TryPlayCard(Card card)
    {
        // Prevent playing during draw
        if (isDrawingCard) return;

        // Get the game controller instance
        GameController gameController = GameController.Instance;
        GameManager gameManager = GameManager.Instance;

        Card topCard = null;
        Player player = null;

        if (gameController != null)
        {
            if (!gameController.playerTurn)
            {
                Debug.Log("Not your turn!");
                return;
            }
            topCard = gameController.discard[gameController.discard.Count - 1];
            player = gameController.player;
        }
        else if (gameManager != null)
        {
            if (!gameManager.playerTurn)
            {
                Debug.Log("Not your turn!");
                return;
            }
            topCard = gameManager.discard[gameManager.discard.Count - 1];
            player = gameManager.player;
        }

        if (topCard == null || player == null) 
        {
            Debug.LogError("topCard or player is null!");
            return;
        }

        // Find the actual card object in player's hand that matches
        Card cardToPlay = player.Hand.Find(c => 
            c.Color == card.Color && 
            c.Type == card.Type && 
            c.Number == card.Number);

        if (cardToPlay == null)
        {
            Debug.LogError($"Card not found in hand! Looking for: Color={card.Color}, Type={card.Type}, Number={card.Number}");
            Debug.Log("Player's hand contents:");
            foreach (var handCard in player.Hand)
            {
                Debug.Log($"  - Color={handCard.Color}, Type={handCard.Type}, Number={handCard.Number}");
            }
            return;
        }

        // Debug matching
        Debug.Log($"=== ATTEMPTING TO PLAY CARD ===");
        Debug.Log($"Card to play: {cardToPlay}");
        Debug.Log($"  Color: {cardToPlay.Color} ({(int)cardToPlay.Color})");
        Debug.Log($"  Type: {cardToPlay.Type} ({(int)cardToPlay.Type})");
        Debug.Log($"  Number: {cardToPlay.Number}");
        
        if (topCard != null)
        {
            Debug.Log($"Top card on discard: {topCard}");
            Debug.Log($"  Color: {topCard.Color} ({(int)topCard.Color})");
            Debug.Log($"  Type: {topCard.Type} ({(int)topCard.Type})");
            Debug.Log($"  Number: {topCard.Number}");
        }
        else
        {
            Debug.LogError("Top card is NULL!");
        }
        
        // Check each match condition
        bool isWild = cardToPlay.Type == CardType.Wild || cardToPlay.Type == CardType.WildDrawFour;
        bool colorMatch = cardToPlay.Color == topCard.Color;
        bool numberMatch = cardToPlay.Type == CardType.Number && topCard.Type == CardType.Number && cardToPlay.Number == topCard.Number;
        bool typeMatch = cardToPlay.Type == topCard.Type && cardToPlay.Type != CardType.Number;
        
        Debug.Log($"Match checks:");
        Debug.Log($"  Is Wild: {isWild}");
        Debug.Log($"  Color Match: {colorMatch}");
        Debug.Log($"  Number Match: {numberMatch}");
        Debug.Log($"  Type Match: {typeMatch}");
        Debug.Log($"FINAL RESULT: Card matches = {cardToPlay.Matches(topCard)}");
        Debug.Log($"================================");

        // Check if card can be played
        if (cardToPlay.Matches(topCard))
        {
            // Handle wild card color selection
            if (cardToPlay.Type == CardType.Wild || cardToPlay.Type == CardType.WildDrawFour)
            {
                // Show color picker and wait for player to choose
                if (ColorPickerUI.Instance != null)
                {
                    ColorPickerUI.Instance.ShowColorPicker((selectedColor) =>
                    {
                        // Set the chosen color
                        cardToPlay.Color = selectedColor;
                        Debug.Log($"Wild card color set to: {selectedColor}");
                        
                        // Now play the card
                        PlayCardAfterColorSelection(cardToPlay, player, gameController, gameManager);
                    });
                    return; // Exit and wait for color selection
                }
                else
                {
                    // Fallback if color picker isn't set up
                    Debug.LogWarning("ColorPickerUI not found! Using random color.");
                    cardToPlay.Color = (CardColor)Random.Range(0, 4);
                }
            }

            // Play the card through the game controller (for non-wild cards)
            PlayCardAfterColorSelection(cardToPlay, player, gameController, gameManager);
        }
        else
        {
            Debug.Log("Cannot play that card!");
        }
    }

    private void PlayCardAfterColorSelection(Card cardToPlay, Player player, GameController gameController, GameManager gameManager)
    {
        if (gameController != null)
        {
            // Record turn end for player
            if (GameDataCollector.Instance != null)
                GameDataCollector.Instance.RecordTurnEnd(true);
            
            // Let GameController handle the card playing (it handles ALL turn logic now)
            gameController.PlayCard(player, cardToPlay);
            
            // Update UI
            UpdateHandDisplay(player);
            
            // Check if player has 1 card and show UNO reminder
            if (player.Hand.Count == 1 && TurnIndicatorUI.Instance != null)
            {
                TurnIndicatorUI.Instance.ShowUNOReminder();
            }
            
            hasCalledUno = false;
        }
        else if (gameManager != null)
        {
            player.Hand.Remove(cardToPlay);
            gameManager.discard.Add(cardToPlay);
            Debug.Log($"Player played {cardToPlay}");
            
            // Update discard pile visual (if available)
            if (discardPile.Instance != null)
                discardPile.Instance.UpdateDiscardVisual();
            
            // Apply card effects
            ApplyCardEffects(cardToPlay, player, gameManager.ai, null);
            
            // Update UI
            UpdateHandDisplay(player);
            
            // End player turn ONLY for regular number cards
            if (cardToPlay.Type == CardType.Number || cardToPlay.Type == CardType.Wild)
            {
                gameManager.playerTurn = false;
            }
            else if (cardToPlay.Type == CardType.WildDrawFour)
            {
                Debug.Log("Wild Draw Four played - you get another turn!");
            }
            
            hasCalledUno = false;
        }
    }

    private void ApplyCardEffects(Card card, Player player, Player opponent, GameController controller)
    {
        if (card.Type == CardType.Skip)
        {
            Debug.Log("Player skipped opponent's turn!");
            if (controller != null)
                controller.playerTurn = true; // Player goes again
        }
        else if (card.Type == CardType.Reverse)
        {
            Debug.Log("Player played Reverse - goes again (2-player rule)!");
            if (controller != null)
                controller.playerTurn = true; // Player goes again in 2-player
        }
        else if (card.Type == CardType.DrawTwo)
        {
            Debug.Log("Opponent draws 2 cards and loses turn!");
            
            // Check if we need to reshuffle before drawing
            if (DeckManager.Instance.deck.Count < 2)
            {
                if (controller != null)
                    controller.ReshuffleDiscardIntoDeck();
            }
            
            opponent.DrawCard(DeckManager.Instance.deck, 2);
            if (controller != null)
                controller.playerTurn = true; // Player goes again after opponent draws
        }
        else if (card.Type == CardType.WildDrawFour)
        {
            Debug.Log("Opponent draws 4 cards and loses turn!");
            
            // Check if we need to reshuffle before drawing
            if (DeckManager.Instance.deck.Count < 4)
            {
                if (controller != null)
                    controller.ReshuffleDiscardIntoDeck();
            }
            
            opponent.DrawCard(DeckManager.Instance.deck, 4);
            if (controller != null)
                controller.playerTurn = true; // Player goes again after opponent draws
        }
    }

    private void OnDrawButtonClicked()
    {
        // Prevent multiple draws
        if (isDrawingCard) return;
        isDrawingCard = true;

        GameController gameController = GameController.Instance;
        GameManager gameManager = GameManager.Instance;
        Player player = null;

        if (gameController != null)
        {
            if (!gameController.playerTurn) 
            {
                isDrawingCard = false;
                return;
            }
            player = gameController.player;
        }
        else if (gameManager != null)
        {
            if (!gameManager.playerTurn) 
            {
                isDrawingCard = false;
                return;
            }
            player = gameManager.player;
        }

        if (player == null) 
        {
            isDrawingCard = false;
            return;
        }

        // Check if deck is empty before drawing
        if (DeckManager.Instance.deck.Count == 0)
        {
            if (gameController != null)
                gameController.ReshuffleDiscardIntoDeck();
            else if (gameManager != null)
                gameManager.ReshuffleDiscardIntoDeck();
        }

        // Draw a single card
        player.DrawCard(DeckManager.Instance.deck, 1);
        Debug.Log("Player drew a card.");
        
        // Record player drew card
        if (GameDataCollector.Instance != null)
            GameDataCollector.Instance.RecordCardsDrawn(true, 1);

        // Play draw sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDrawSound();
        
        // Play draw particle effect
        if (ParticleEffectsManager.Instance != null)
            ParticleEffectsManager.Instance.PlayDrawEffect(Vector3.zero);

        // Track that player drew cards (for achievements)
        if (gameController != null)
        {
            gameController.OnPlayerDrewCard();
        }
        
        // Record turn end for player
        if (GameDataCollector.Instance != null)
            GameDataCollector.Instance.RecordTurnEnd(true);

        // Update hand display
        UpdateHandDisplay(player);

        // End player turn
        if (gameController != null)
            gameController.playerTurn = false;
        else if (gameManager != null)
            gameManager.playerTurn = false;

        // FIXED: Only reset UNO flag if player now has MORE than 1 card
        if (player.Hand.Count > 1)
        {
            hasCalledUno = false;
        }
        
        isDrawingCard = false;
    }

    private void OnUnoButtonClicked()
    {
        hasCalledUno = true;
        Debug.Log("UNO!");

        // CRITICAL FIX: Also set Player.UnoPressed to stop TurnManager UnoWindow coroutine penalty
        GameController gameController = GameController.Instance;
        GameManager gameManager = GameManager.Instance;
        
        if (gameController != null && gameController.player != null)
        {
            gameController.player.UnoPressed = true;
        }
        else if (gameManager != null && gameManager.player != null)
        {
            gameManager.player.UnoPressed = true;
        }

        // Play UNO sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUnoSound();
        
        // Track achievement
        if (AchievementManager.Instance != null)
            AchievementManager.Instance.OnUnoCalledSuccessfully();
        
        if (unoButton != null)
            unoButton.gameObject.SetActive(false);
    }

    private void UpdateDrawButtonState()
    {
        if (drawButton == null) return;

        GameController gameController = GameController.Instance;
        GameManager gameManager = GameManager.Instance;
        
        bool isPlayerTurn = false;
        if (gameController != null)
            isPlayerTurn = gameController.playerTurn;
        else if (gameManager != null)
            isPlayerTurn = gameManager.playerTurn;

        drawButton.interactable = isPlayerTurn;
    }

    void Update()
    {
        UpdateDrawButtonState();
    }

    public void DisableAllControls()
    {
        // Disable draw button
        if (drawButton != null)
            drawButton.interactable = false;

        // Disable UNO button
        if (unoButton != null)
            unoButton.gameObject.SetActive(false);

        // Disable all card buttons
        foreach (Transform child in handContainer)
        {
            Button cardButton = child.GetComponent<Button>();
            if (cardButton != null)
                cardButton.interactable = false;
        }
    }

    /// <summary>
    /// Reset the UNO called flag - call this when player is forced to draw cards
    /// </summary>
    public void ResetUnoFlag()
    {
        if (hasCalledUno)
        {
            Debug.Log("UNO flag reset - player now has more than 1 card");
            hasCalledUno = false;
        }
    }
}
