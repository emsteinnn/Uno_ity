using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Card cardData;
    public Image cardImage;
    
    private bool isPlayerCard = true;

    public void SetupCard(Card card, bool isPlayer = true)
    {
        cardData = card;
        isPlayerCard = isPlayer;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (cardData == null || cardImage == null) return;

        // Get sprite from database
        if (CardSpritesDatabase.Instance != null)
        {
            Sprite cardSprite = CardSpritesDatabase.Instance.GetCardSprite(cardData);
            if (cardSprite != null)
            {
                cardImage.sprite = cardSprite;
                cardImage.color = Color.white; // Reset color to show sprite properly
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"CardUI: OnPointerClick triggered! Card: {cardData}");
        
        if (!isPlayerCard) return;
        
        // Check if it's the player's turn
        if (GameController.Instance != null && !GameController.Instance.playerTurn) return;
        if (GameManager.Instance != null && !GameManager.Instance.playerTurn) return;

        // Try to play this card
        PlayerHandUI.Instance?.TryPlayCard(cardData);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"CardUI: OnPointerEnter triggered! isPlayerCard={isPlayerCard}, cardData={cardData}, Instance={CardTooltipUI.Instance != null}");
        
        // Show tooltip when hovering over card (only for player cards)
        if (isPlayerCard && cardData != null && CardTooltipUI.Instance != null)
        {
            CardTooltipUI.Instance.OnCardHover(cardData, transform.position);
        }
        else
        {
            if (!isPlayerCard) Debug.Log("CardUI: Not a player card, skipping tooltip");
            if (cardData == null) Debug.Log("CardUI: cardData is null!");
            if (CardTooltipUI.Instance == null) Debug.Log("CardUI: CardTooltipUI.Instance is null!");
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("CardUI: OnPointerExit triggered!");
        // Hide tooltip when mouse leaves card
        if (CardTooltipUI.Instance != null)
        {
            CardTooltipUI.Instance.OnCardExit();
        }
    }

    public bool CanPlayOn(Card topCard)
    {
        return cardData.Matches(topCard);
    }
}
