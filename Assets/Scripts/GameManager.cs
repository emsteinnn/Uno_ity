using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;
    public Player player;
    public Player ai;
    public List<Card> discard = new List<Card>();
    public bool playerTurn = true;

    void Awake() {
        Instance = this;
    }

    void Start() {
        DeckManager.Instance.SetupDeck();
        player = new Player("Player");
        ai = new Player("AI", true);

        for (int i = 0; i < 7; i++) {
            player.DrawCard(DeckManager.Instance.deck);
            ai.DrawCard(DeckManager.Instance.deck);
        }

        discard.Add(DeckManager.Instance.DrawCard());
        Debug.Log($"Starting card: {TopCard()}");

        // Update player's hand UI
        if (PlayerHandUI.Instance != null)
            PlayerHandUI.Instance.UpdateHandDisplay(player);

        StartCoroutine(GameLoop());
    }

    Card TopCard() => discard.Last();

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

    IEnumerator GameLoop() {
        while (true) {
            if (player.Hand.Count == 0 || ai.Hand.Count == 0)
                break;

            if (playerTurn) {
                Debug.Log("Your turn!");
                
                // Update player hand UI
                if (PlayerHandUI.Instance != null)
                    PlayerHandUI.Instance.UpdateHandDisplay(player);
                
                // Wait for player to make a move (click card or draw button)
                yield return new WaitUntil(() => !playerTurn);
            } else {
                Debug.Log("AI's turn...");
                yield return new WaitForSeconds(1f);

                // Get AI's card (AIManager handles visualization internally)
                Card aiCard = AIManager.Instance.ChooseCard(ai, TopCard());

                if (aiCard != null) {
                    PlayCard(ai, aiCard);
                } else {
                    // Check if deck is empty before AI draws
                    if (DeckManager.Instance.deck.Count == 0)
                    {
                        ReshuffleDiscardIntoDeck();
                    }
                    
                    ai.DrawCard(DeckManager.Instance.deck);
                    Debug.Log("AI drew a card.");
                }
                
                playerTurn = true;
            }

            // Use the new StartUnoWindow method that prevents duplicates
            if (player.Hand.Count == 1) TurnManager.Instance.StartUnoWindow(player);
            if (ai.Hand.Count == 1) TurnManager.Instance.StartUnoWindow(ai);

            yield return new WaitForSeconds(0.5f);
        }

        if (player.Hand.Count == 0)
            Debug.Log("You win!");
        else
            Debug.Log("AI wins!");
    }

    void PlayCard(Player p, Card card) {
        p.Hand.Remove(card);
        discard.Add(card);
        Debug.Log($"{p.Name} played {card}");

        // Handle effects
        if (card.Type == CardType.Reverse)
            Debug.Log("Direction reversed (ignored in 2-player game).");
        else if (card.Type == CardType.Skip) {
            Debug.Log($"{p.Name} skipped opponent’s turn!");
            playerTurn = p.IsAI; 
        } else if (card.Type == CardType.DrawTwo) {
            Debug.Log($"{p.Name} forces opponent to draw 2 cards!");
            if (p.IsAI) player.DrawCard(DeckManager.Instance.deck, 2);
            else ai.DrawCard(DeckManager.Instance.deck, 2);
        } else if (card.Type == CardType.WildDrawFour) {
            Debug.Log($"{p.Name} played Wild Draw Four!");
            if (p.IsAI) player.DrawCard(DeckManager.Instance.deck, 4);
            else ai.DrawCard(DeckManager.Instance.deck, 4);
        }
    }
}
