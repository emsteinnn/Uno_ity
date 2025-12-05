using UnityEngine;

public class CardSpritesDatabase : MonoBehaviour
{
    public static CardSpritesDatabase Instance;

    [Header("Red Cards")]

    public Sprite red1;
    public Sprite red2;
    public Sprite red3;
    public Sprite red4;
    public Sprite red5;
    public Sprite red6;
    public Sprite red7;
    public Sprite red8;
    public Sprite red9;
    public Sprite redSkip;
    public Sprite redReverse;
    public Sprite redDrawTwo;

    [Header("Blue Cards")]
    
    public Sprite blue1;
    public Sprite blue2;
    public Sprite blue3;
    public Sprite blue4;
    public Sprite blue5;
    public Sprite blue6;
    public Sprite blue7;
    public Sprite blue8;
    public Sprite blue9;
    public Sprite blueSkip;
    public Sprite blueReverse;
    public Sprite blueDrawTwo;

    [Header("Green Cards")]
 
    public Sprite green1;
    public Sprite green2;
    public Sprite green3;
    public Sprite green4;
    public Sprite green5;
    public Sprite green6;
    public Sprite green7;
    public Sprite green8;
    public Sprite green9;
    public Sprite greenSkip;
    public Sprite greenReverse;
    public Sprite greenDrawTwo;

    [Header("Yellow Cards")]

    public Sprite yellow1;
    public Sprite yellow2;
    public Sprite yellow3;
    public Sprite yellow4;
    public Sprite yellow5;
    public Sprite yellow6;
    public Sprite yellow7;
    public Sprite yellow8;
    public Sprite yellow9;
    public Sprite yellowSkip;
    public Sprite yellowReverse;
    public Sprite yellowDrawTwo;

    [Header("Wild Cards")]
    public Sprite wild;
    public Sprite wildDrawFour;

    [Header("Card Back")]
    public Sprite cardBack;

    void Awake()
    {
        Instance = this;
    }
  
    public Sprite GetCardSprite(Card card)
    {
        if (card == null) return cardBack;

        // Wild cards
        if (card.Type == CardType.Wild) return wild;
        if (card.Type == CardType.WildDrawFour) return wildDrawFour;

        // Color-specific cards
        switch (card.Color)
        {
            case CardColor.Red:
                return GetRedCardSprite(card);
            case CardColor.Blue:
                return GetBlueCardSprite(card);
            case CardColor.Green:
                return GetGreenCardSprite(card);
            case CardColor.Yellow:
                return GetYellowCardSprite(card);
        }

        return cardBack;
    }

    private Sprite GetRedCardSprite(Card card)
    {
        switch (card.Type)
        {
            case CardType.Number:
                switch (card.Number)
                {
      
                    case 1: return red1;
                    case 2: return red2;
                    case 3: return red3;
                    case 4: return red4;
                    case 5: return red5;
                    case 6: return red6;
                    case 7: return red7;
                    case 8: return red8;
                    case 9: return red9;
                }
                break;
            case CardType.Skip: return redSkip;
            case CardType.Reverse: return redReverse;
            case CardType.DrawTwo: return redDrawTwo;
        }
        return cardBack;
    }

    private Sprite GetBlueCardSprite(Card card)
    {
        switch (card.Type)
        {
            case CardType.Number:
                switch (card.Number)
                {
         
                    case 1: return blue1;
                    case 2: return blue2;
                    case 3: return blue3;
                    case 4: return blue4;
                    case 5: return blue5;
                    case 6: return blue6;
                    case 7: return blue7;
                    case 8: return blue8;
                    case 9: return blue9;
                }
                break;
            case CardType.Skip: return blueSkip;
            case CardType.Reverse: return blueReverse;
            case CardType.DrawTwo: return blueDrawTwo;
        }
        return cardBack;
    }

    private Sprite GetGreenCardSprite(Card card)
    {
        switch (card.Type)
        {
            case CardType.Number:
                switch (card.Number)
                {
                   
                    case 1: return green1;
                    case 2: return green2;
                    case 3: return green3;
                    case 4: return green4;
                    case 5: return green5;
                    case 6: return green6;
                    case 7: return green7;
                    case 8: return green8;
                    case 9: return green9;
                }
                break;
            case CardType.Skip: return greenSkip;
            case CardType.Reverse: return greenReverse;
            case CardType.DrawTwo: return greenDrawTwo;
        }
        return cardBack;
    }

    private Sprite GetYellowCardSprite(Card card)
    {
        switch (card.Type)
        {
            case CardType.Number:
                switch (card.Number)
                {
                 
                    case 1: return yellow1;
                    case 2: return yellow2;
                    case 3: return yellow3;
                    case 4: return yellow4;
                    case 5: return yellow5;
                    case 6: return yellow6;
                    case 7: return yellow7;
                    case 8: return yellow8;
                    case 9: return yellow9;
                }
                break;
            case CardType.Skip: return yellowSkip;
            case CardType.Reverse: return yellowReverse;
            case CardType.DrawTwo: return yellowDrawTwo;
        }
        return cardBack;
    }
}
