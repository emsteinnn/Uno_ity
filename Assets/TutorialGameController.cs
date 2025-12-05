using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TutorialGameController : MonoBehaviour
{
    public static TutorialGameController Instance;
    public Player player;
    public Player ai;
    public List<Card> discard = new List<Card>();
    // Removed unused field: private bool playerDrewCards = false;
    public bool playerTurn = true;

    [Header("Tutorial Dependencies")]
    public GameObject tutorialCanvas;
    public GameObject gameCanvas;
    public MainMenu_Controller panelController; // Script that contains goToPage()

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        DeckManager.Instance.SetupDeck();
        player = new Player("Player");
        ai = new Player("AI", isAI: true);

        for (int i = 0; i < 7; i++)
        {
            player.DrawCard(DeckManager.Instance.deck);
            ai.DrawCard(DeckManager.Instance.deck);
        }
        
        Debug.Log($"Tutorial Start: Player has {player.Hand.Count} cards, AI has {ai.Hand.Count} cards");

        Card startingCard = DeckManager.Instance.DrawCard();
        while (startingCard.Type == CardType.Wild || startingCard.Type == CardType.WildDrawFour)
        {
            DeckManager.Instance.deck.Add(startingCard);
            startingCard = DeckManager.Instance.DrawCard();
        }

        discard.Add(startingCard);
        Debug.Log($"Starting card: {TopCard()}");

        if (PlayerHandUI.Instance != null)
            PlayerHandUI.Instance.UpdateHandDisplay(player);

        if (AIHandUI.Instance != null)
            AIHandUI.Instance.UpdateAICardCount(ai.Hand.Count);

        StartCoroutine(GameLoop());
    }

    Card TopCard() => discard.Last();

    IEnumerator GameLoop()
    {
        while (true)
        {
            if (player.Hand.Count == 0) break;

            if (playerTurn)
            {
                Debug.Log("Your turn!");

                if (TurnIndicatorUI.Instance != null)
                    TurnIndicatorUI.Instance.ShowPlayerTurn();

                if (PlayerHandUI.Instance != null)
                    PlayerHandUI.Instance.UpdateHandDisplay(player);

                yield return new WaitUntil(() => !playerTurn);
            }
            else
            {
                Debug.Log("AI's turn...");

                if (TurnIndicatorUI.Instance != null)
                    TurnIndicatorUI.Instance.ShowAITurn();

                ai.ShowHand();

                yield return new WaitForSeconds(1f); // Simulate thinking

                Card aiCard = AIManager.Instance.ChooseCard(ai, TopCard());
                if (aiCard != null)
                {
                    PlayCard(ai, aiCard);
                }
                else
                {
                    if (DeckManager.Instance.deck.Count == 0)
                        ReshuffleDiscardIntoDeck();

                    ai.DrawCard(DeckManager.Instance.deck);
                    Debug.Log("AI drew a card.");

                    if (AIHandUI.Instance != null)
                        AIHandUI.Instance.UpdateAICardCount(ai.Hand.Count);

                    playerTurn = true;
                }
            }

            if (player.Hand.Count == 1)
                StartCoroutine(TurnManager.Instance.UnoWindow(player));
            if (ai.Hand.Count == 1)
                StartCoroutine(TurnManager.Instance.UnoWindow(ai));

            yield return new WaitForSeconds(0.5f);
        }

        // Player always wins
        HandleTutorialWin();
    }

    void HandleTutorialWin()
    {
        Debug.Log("Tutorial Win Triggered!");

        // Hide game canvas and show tutorial UI
        if (gameCanvas != null) gameCanvas.SetActive(false);
        if (tutorialCanvas != null) tutorialCanvas.SetActive(true);

        // Go to next tutorial page
        if (panelController != null)
            panelController.goToMenu(3);
    }

    public void PlayCard(Player p, Card card)
    {
        p.Hand.Remove(card);
        discard.Add(card);
        Debug.Log($"{p.Name} played {card}");

        discardPile.Instance.UpdateDiscardVisual();

        if (PlayerHandUI.Instance != null && !p.IsAI)
            PlayerHandUI.Instance.UpdateHandDisplay(p);
        if (AIHandUI.Instance != null && p.IsAI)
            AIHandUI.Instance.UpdateAICardCount(p.Hand.Count);

        if (p.Hand.Count == 0)
        {
            HandleTutorialWin();
            return;
        }

        // Minimal tutorial effects
        playerTurn = p.IsAI ? true : false;
    }

    public void ReshuffleDiscardIntoDeck()
    {
        if (discard.Count <= 1)
            return;

        Card topCard = discard.Last();
        discard.RemoveAt(discard.Count - 1);

        DeckManager.Instance.deck.AddRange(discard);
        discard.Clear();
        discard.Add(topCard);

        DeckManager.Instance.Shuffle();
    }

    public void OnPlayerDrewCard()
    {
        // Track that player drew a card (for future achievement tracking)
    }
}
