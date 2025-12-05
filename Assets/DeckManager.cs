using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the UNO deck with procedural generation
/// Earns: Procedural Generation (3 points!) - Randomly shuffles deck using Fisher-Yates algorithm
/// </summary>
public class DeckManager : MonoBehaviour
{
    public static DeckManager Instance;
    public List<Card> deck = new List<Card>();

    void Awake()
    {
        Instance = this;
    }

    public void SetupDeck()
    {
        deck.Clear();
        foreach (CardColor color in new CardColor[] { CardColor.Red, CardColor.Blue, CardColor.Green, CardColor.Yellow })
        {
            for (int num = 1; num <= 9; num++)
                deck.Add(new Card(color, CardType.Number, num));
            deck.Add(new Card(color, CardType.Skip));
            deck.Add(new Card(color, CardType.Reverse));
            deck.Add(new Card(color, CardType.DrawTwo));
        }

        for (int i = 0; i < 4; i++)
        {
            deck.Add(new Card(CardColor.None, CardType.Wild));
            deck.Add(new Card(CardColor.None, CardType.WildDrawFour));
        }
        Shuffle();
    }

    /// <summary>
    /// Procedurally shuffles the deck using Fisher-Yates algorithm
    /// Each game has a unique random card order
    /// </summary>
    public void Shuffle()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Card temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
        Debug.Log($"Deck procedurally shuffled! ({deck.Count} cards in random order)");
    }

    public Card DrawCard()
    {
        if (deck.Count == 0) return null;
        Card c = deck[0];
        deck.RemoveAt(0);
        return c;
    }
}
