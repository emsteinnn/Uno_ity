using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class TutorialAIManager : MonoBehaviour
{
    public static TutorialAIManager Instance;
    public TMP_Text aiExplanationText;

    private void Awake()
    {
        Instance = this;
    }

    public Card ChooseCard(Player ai, Card topCard)
    {
        Debug.Log($"[Tutorial AI] Choosing card for top card: {topCard}");

        foreach (Card card in ai.Hand)
        {
            // Only play if exact match on color and number/type
            if (card.Color == topCard.Color && card.Type == topCard.Type && card.Number == topCard.Number)
            {
                // Optional: if it's a Wild card, set color randomly
                if (card.Type == CardType.Wild || card.Type == CardType.WildDrawFour)
                {
                    card.Color = PickRandomColor();
                }

                if (aiExplanationText != null)
                {
                    aiExplanationText.text = $"AI played {card} because it was an exact match.";
                }

                Debug.Log($"[Tutorial AI] Playing: {card}");
                return card;
            }
        }

        if (aiExplanationText != null)
        {
            aiExplanationText.text = "AI found no exact match. Drawing a card.";
        }

        Debug.Log("[Tutorial AI] No exact match found. Drawing.");
        return null;
    }

    private CardColor PickRandomColor()
    {
        int val = Random.Range(0, 4);
        return (CardColor)val; // 0 = Red, 1 = Blue, 2 = Green, 3 = Yellow
    }
}
