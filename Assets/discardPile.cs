using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Drawing;

public class discardPile : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static discardPile Instance;
    public Card tempCard;
    void Awake() { Instance = this; }
    public Image discardImage; // Assign in Inspector
    public Sprite[] redSprites;    // 12 total: 0–9, Skip, Reverse, DrawTwo
    public Sprite[] blueSprites;
    public Sprite[] greenSprites;
    public Sprite[] yellowSprites;

    //WIld Stuff
    public UISpriteAnimator animator; // Assign in Inspector
    public Sprite[] wildRedAnimFrames;
    public Sprite[] wildGreenAnimFrames;
    public Sprite[] wildBlueAnimFrames;
    public Sprite[] wildYellowAnimFrames;

    public Sprite[] wildDrawFourRedAnimFrames;
    public Sprite[] wildDrawFourGreenAnimFrames;
    public Sprite[] wildDrawFourBlueAnimFrames;
    public Sprite[] wildDrawFourYellowAnimFrames;
    public Sprite wildSprite;
    public Sprite wildDrawFourSprite;

    void Start()
    {
        UpdateDiscardVisual(); // Initial update
    }

    //void Update()
    //{
    //    // You can make this more efficient with event-based updates
    //    UpdateDiscardVisual();
    //}

   public void UpdateDiscardVisual()
    {
        List<Card> discard = GameController.Instance.discard;
        if (discard == null || discard.Count == 0) return;

        Card top = discard[^1]; // Top of discard pile
        discardImage.sprite = GetSpriteForCard(top);
    }

    Sprite GetSpriteForCard(Card card)
    {
        // Stop any current animation
        animator.Stop();
        switch (card.Type)
        {
            case CardType.Number:
                return GetColorArray(card.Color)?[card.Number-1];
            case CardType.Skip:
                return GetColorArray(card.Color)?[11];
            case CardType.Reverse:
                return GetColorArray(card.Color)?[9];
            case CardType.DrawTwo:
                return GetColorArray(card.Color)?[10];

            case CardType.Wild:
                //return wildSprite;
                PlayWildAnimation(card.Color, false);
                return null; // Don’t assign a sprite manually
            case CardType.WildDrawFour:
                //return wildDrawFourSprite;
                PlayWildAnimation(card.Color, true);
                return null;
            default:
                return null;
        }
    }
    public void startAnimation(CardColor cardColor)
    {
        switch (tempCard.Type)
        {

           case CardType.Wild:
                PlayWildAnimation(tempCard.Color, false);
                break; // Don’t assign a sprite manually
            case CardType.WildDrawFour:
                PlayWildAnimation(tempCard.Color, true);
                break;
            default:
                break;
              
        }
    }
    public void PlayWildAnimation(CardColor color, bool isDrawFour)
    {
        Sprite[] frames = (color, isDrawFour) switch
        {
            (CardColor.Red, false) => wildRedAnimFrames,
            (CardColor.Green, false) => wildGreenAnimFrames,
            (CardColor.Blue, false) => wildBlueAnimFrames,
            (CardColor.Yellow, false) => wildYellowAnimFrames,

            (CardColor.Red, true) => wildDrawFourRedAnimFrames,
            (CardColor.Green, true) => wildDrawFourGreenAnimFrames,
            (CardColor.Blue, true) => wildDrawFourBlueAnimFrames,
            (CardColor.Yellow, true) => wildDrawFourYellowAnimFrames,
            _ => null
        };

        if (frames != null)
            animator.Play(frames);
    }

    public void TestAnimation()
    {
        PlayWildAnimation(CardColor.Blue, true);
    }

    Sprite[] GetColorArray(CardColor color)
    {
        return color switch
        {
            CardColor.Red => redSprites,
            CardColor.Blue => blueSprites,
            CardColor.Green => greenSprites,
            CardColor.Yellow => yellowSprites,
            _ => null
        };
    }
}
