using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Displays a tooltip when hovering over cards to explain their purpose
/// Helps players remember what each card type does
/// </summary>
public class CardTooltipUI : MonoBehaviour
{
    public static CardTooltipUI Instance;

    [Header("Tooltip UI")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipTitle;
    public TextMeshProUGUI tooltipDescription;
    public Image tooltipBackground;

    [Header("Settings")]
    public Vector2 tooltipOffset = new Vector2(0, 100); // Offset from card position
    public float showDelay = 0.3f; // Delay before showing tooltip (reduced from 1.0s)
    public bool useFixedPosition = true; // Use fixed position instead of following mouse
    public Vector2 fixedPosition = new Vector2(0, 200); // Fixed position from top-center of screen

    private RectTransform tooltipRect;
    private bool isShowing = false;
    private float hoverTimer = 0f;
    private Card hoveredCard = null;
    private Card lastCard = null; // Track last card we showed tooltip for
    private float hideDelay = 0.1f; // Small delay before hiding to handle quick card switches
    private float hideTimer = 0f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("CardTooltipUI Instance created successfully!");
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (tooltipPanel != null)
        {
            tooltipRect = tooltipPanel.GetComponent<RectTransform>();
            
            // Make sure CardTooltipUI itself is properly positioned in canvas
            RectTransform thisRect = GetComponent<RectTransform>();
            if (thisRect != null)
            {
                // Reset this object's position to center of canvas
                thisRect.anchorMin = new Vector2(0.5f, 0.5f);
                thisRect.anchorMax = new Vector2(0.5f, 0.5f);
                thisRect.anchoredPosition = Vector2.zero;
                thisRect.localScale = Vector3.one;
                Debug.Log("CardTooltipUI: Reset parent RectTransform to canvas center");
            }
            
            // Set initial position if using fixed position
            if (useFixedPosition)
            {
                UpdateTooltipPosition();
                Debug.Log($"CardTooltipUI: Using FIXED position at X={fixedPosition.x}, Y={fixedPosition.y}");
            }
            else
            {
                Debug.Log("CardTooltipUI: Using MOUSE-FOLLOWING position (useFixedPosition is OFF!)");
            }
            
            tooltipPanel.SetActive(false);
            Debug.Log("CardTooltipUI initialized - tooltip panel found and hidden");
        }
        else
        {
            Debug.LogError("CardTooltipUI: Tooltip Panel is not assigned!");
        }
    }

    void Update()
    {
        // Handle hide delay - if we're waiting to hide
        if (hideTimer > 0)
        {
            hideTimer -= Time.deltaTime;
            // If timer expires and still no card hovered, hide
            if (hideTimer <= 0 && hoveredCard == null)
            {
                HideTooltip();
            }
        }

        // Handle hover delay - only if not already showing
        if (hoveredCard != null && !isShowing)
        {
            hoverTimer += Time.deltaTime;
            if (hoverTimer >= showDelay)
            {
                ShowTooltipImmediate();
            }
        }
        // If showing and we're hovering over a different card, update content immediately
        else if (hoveredCard != null && isShowing && hoveredCard != lastCard)
        {
            SetTooltipContent(hoveredCard);
            lastCard = hoveredCard;
        }
    }

    /// <summary>
    /// Call this when player hovers over a card
    /// </summary>
    public void OnCardHover(Card card, Vector3 cardPosition)
    {
        // Cancel any pending hide
        hideTimer = 0f;
        
        // If already showing tooltip, just update the card content
        if (isShowing)
        {
            hoveredCard = card;
            // Content will be updated in Update() if card changed
        }
        else if (hoveredCard == null)
        {
            // Start new hover - only if we weren't already hovering
            hoveredCard = card;
            hoverTimer = 0f;
        }
        else
        {
            // We're switching from one card to another - keep the timer
            hoveredCard = card;
        }
    }

    /// <summary>
    /// Call this when player stops hovering over a card
    /// </summary>
    public void OnCardExit()
    {
        // Don't hide immediately - start a short timer
        // This prevents flickering when moving between cards
        hoveredCard = null;
        hoverTimer = 0f;
        hideTimer = hideDelay;
    }

    private void ShowTooltipImmediate()
    {
        if (tooltipPanel == null || hoveredCard == null)
        {
            Debug.LogWarning($"CardTooltipUI: Cannot show tooltip - Panel:{tooltipPanel != null}, Card:{hoveredCard != null}");
            return;
        }

        Debug.Log($"CardTooltipUI: Showing tooltip for {hoveredCard}");
        
        // Position tooltip BEFORE activating to prevent flicker
        UpdateTooltipPosition();
        
        // Set tooltip content based on card type
        SetTooltipContent(hoveredCard);
        lastCard = hoveredCard;
        
        // Now activate the panel
        isShowing = true;
        tooltipPanel.SetActive(true);
        
        Debug.Log($"CardTooltipUI: Tooltip panel activated! Position: {tooltipRect.position}");
    }

    private void SetTooltipContent(Card card)
    {
        string title = "";
        string description = "";

        switch (card.Type)
        {
            case CardType.Number:
                title = $"{card.Color} {card.Number}";
                description = "Regular card. Match the color or number.\nPasses turn to opponent.";
                break;

            case CardType.Skip:
                title = $"{card.Color} SKIP";
                description = "Opponent loses their turn!\n\n<b>You go again!</b>";
                break;

            case CardType.Reverse:
                title = $"{card.Color} REVERSE";
                description = "Reverses turn direction.\nIn 2-player: <b>You go again!</b>";
                break;

            case CardType.DrawTwo:
                title = $"{card.Color} DRAW TWO";
                description = "Opponent draws 2 cards and loses turn.\n\n<b>You go again!</b>\n\n Powerful!";
                break;

            case CardType.Wild:
                title = "WILD CARD";
                description = "Can be played on ANY card!\nYou choose the new color.\n\n Very powerful!";
                break;

            case CardType.WildDrawFour:
                title = "WILD DRAW FOUR";
                description = "Can be played on ANY card!\nOpponent draws 4 cards.\n<b>You go again!</b>\nYou choose the new color.\n\n MOST POWERFUL!";
                break;

            default:
                title = card.ToString();
                description = "Card";
                break;
        }

        if (tooltipTitle != null)
            tooltipTitle.text = title;

        if (tooltipDescription != null)
            tooltipDescription.text = description;

        // Color the background based on card color
        if (tooltipBackground != null)
        {
            Color bgColor = GetCardColor(card.Color);
            bgColor.a = 0.95f; // Semi-transparent
            tooltipBackground.color = bgColor;
        }
    }

    private Color GetCardColor(CardColor cardColor)
    {
        switch (cardColor)
        {
            case CardColor.Red:
                return new Color(0.8f, 0.2f, 0.2f);
            case CardColor.Blue:
                return new Color(0.2f, 0.4f, 0.8f);
            case CardColor.Green:
                return new Color(0.2f, 0.7f, 0.3f);
            case CardColor.Yellow:
                return new Color(0.9f, 0.8f, 0.2f);
            default:
                return new Color(0.3f, 0.3f, 0.3f); // Dark gray for Wild cards
        }
    }

    private void UpdateTooltipPosition()
    {
        if (tooltipRect == null) return;

        if (useFixedPosition)
        {
            // For Camera mode canvas, use anchored position instead of screen position
            Canvas parentCanvas = tooltipPanel.GetComponentInParent<Canvas>();
            
            if (parentCanvas != null && parentCanvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                // Camera mode - use anchored position
                // Set anchors to top-center first
                tooltipRect.anchorMin = new Vector2(0.5f, 1f);
                tooltipRect.anchorMax = new Vector2(0.5f, 1f);
                tooltipRect.pivot = new Vector2(0.5f, 1f);
                
                // Set position relative to top-center
                tooltipRect.anchoredPosition = new Vector2(fixedPosition.x, -fixedPosition.y);
                
                Debug.Log($"CardTooltipUI: Camera mode positioning - anchoredPos: {tooltipRect.anchoredPosition}");
            }
            else
            {
                // Overlay mode - use screen position
                Vector3 tooltipPos = new Vector3(
                    (Screen.width / 2f) + fixedPosition.x,
                    Screen.height - fixedPosition.y,
                    0
                );
                tooltipRect.position = tooltipPos;
                
                Debug.Log($"CardTooltipUI: Overlay mode positioning - screenPos: {tooltipRect.position}");
            }
        }
        else
        {
            // Position tooltip at mouse position with offset
            Vector3 mousePos = Input.mousePosition;
            Vector3 tooltipPos = mousePos + new Vector3(tooltipOffset.x, tooltipOffset.y, 0);

            // Keep tooltip on screen
            Vector2 screenSize = new Vector2(Screen.width, Screen.height);
            float halfWidth = tooltipRect.rect.width / 2;
            float halfHeight = tooltipRect.rect.height / 2;

            // Clamp to screen bounds
            tooltipPos.x = Mathf.Clamp(tooltipPos.x, halfWidth, screenSize.x - halfWidth);
            tooltipPos.y = Mathf.Clamp(tooltipPos.y, halfHeight, screenSize.y - halfHeight);

            tooltipRect.position = tooltipPos;
        }
    }

    private void HideTooltip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
        isShowing = false;
    }

    /// <summary>
    /// Show tooltip for a specific card type (for tutorial or help)
    /// </summary>
    public void ShowCardHelp(CardType cardType, CardColor color = CardColor.Red)
    {
        Card dummyCard = new Card(color, cardType, 0);
        hoveredCard = dummyCard;
        hoverTimer = showDelay; // Show immediately
        ShowTooltipImmediate();
    }

    /// <summary>
    /// Quick show without hover delay (for immediate display)
    /// </summary>
    public void ShowTooltipQuick(Card card)
    {
        hoveredCard = card;
        ShowTooltipImmediate();
    }
}
