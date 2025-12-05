using UnityEngine;

public enum CardColor { Red, Blue, Green, Yellow, None }
public enum CardType { Number, Skip, Reverse, DrawTwo, Wild, WildDrawFour }

[System.Serializable]
public class Card
{
    public CardColor Color;
    public CardType Type;
    public int Number;
    public bool isWild => Type == CardType.Wild || Type == CardType.WildDrawFour;

    public bool isSpecial =>
        Type == CardType.Skip ||
        Type == CardType.Reverse ||
        Type == CardType.DrawTwo;


    public Card(CardColor color, CardType type, int number = -1)
    {
        Color = color;
        Type = type;
        Number = number;
    }

    // Check if this card can be played on top of another
    public bool Matches(Card other)
    {
        if (Type == CardType.Wild || Type == CardType.WildDrawFour) return true;
        if (Color == other.Color) return true;
        if (Type == CardType.Number && other.Type == CardType.Number && Number == other.Number) return true;
        if (Type == other.Type && Type != CardType.Number) return true;
        return false;
    }

    public override string ToString()
    {
        if (Type == CardType.Number) return $"{Color} {Number}";
        return $"{Color} {Type}";
    }
}
