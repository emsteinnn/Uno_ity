using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player
{
    public string Name;
    public List<Card> Hand = new List<Card>();
    public bool IsAI;
    public bool UnoPressed = false;

    public Player(string name, bool isAI = false)
    {
        Name = name;
        IsAI = isAI;
    }

    public void DrawCard(List<Card> deck, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            if (deck.Count == 0)
            {
                Debug.Log("Deck empty! Reshuffling discard pile soon...");
                break;
            }
            Hand.Add(deck[0]);
            deck.RemoveAt(0);
        }
    }

    public void ShowHand()
    {
        string cards = string.Join(", ", Hand.Select(c => c.ToString()));
        Debug.Log($"{Name}'s hand: {cards}");
    }

    public bool HasPlayableCard(Card topCard)
    {
        return Hand.Any(c => c.Matches(topCard));
    }

    public void PressUno()
    {
        UnoPressed = true;
        Debug.Log($"{Name} pressed UNO!");
    }
}
