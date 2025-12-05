using UnityEngine;
using UnityEngine.UI;
using System;

public class ColorPickerUI : MonoBehaviour
{
    public static ColorPickerUI Instance;
    public discardPile pile;
    [Header("Color Picker Panel")]
    public GameObject colorPickerPanel;
    
    [Header("Color Buttons")]
    public Button redButton;
    public Button blueButton;
    public Button greenButton;
    public Button yellowButton;

    private Action<CardColor> onColorSelected;
    public CardColor tempColor;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Hide panel at start
        if (colorPickerPanel != null)
        {
            colorPickerPanel.SetActive(false);
        }
    }

    void Start()
    {
        Debug.Log("=== ColorPickerUI Start ===");
        Debug.Log($"ColorPickerPanel assigned: {colorPickerPanel != null}");
        Debug.Log($"Red button assigned: {redButton != null}");
        Debug.Log($"Blue button assigned: {blueButton != null}");
        Debug.Log($"Green button assigned: {greenButton != null}");
        Debug.Log($"Yellow button assigned: {yellowButton != null}");
        
        // Setup button listeners
        if (redButton != null)
        {
            redButton.onClick.AddListener(() => SelectColor(CardColor.Red));
            Debug.Log("Red button listener added");
        }
        else
        {
            Debug.LogError("RED BUTTON NOT ASSIGNED!");
        }
        
        if (blueButton != null)
        {
            blueButton.onClick.AddListener(() => SelectColor(CardColor.Blue));
            Debug.Log("Blue button listener added");
        }
        else
        {
            Debug.LogError("BLUE BUTTON NOT ASSIGNED!");
        }
        
        if (greenButton != null)
        {
            greenButton.onClick.AddListener(() => SelectColor(CardColor.Green));
            Debug.Log("Green button listener added");
        }
        else
        {
            Debug.LogError("GREEN BUTTON NOT ASSIGNED!");
        }
        
        if (yellowButton != null)
        {
            yellowButton.onClick.AddListener(() => SelectColor(CardColor.Yellow));
            Debug.Log("Yellow button listener added");
        }
        else
        {
            Debug.LogError("YELLOW BUTTON NOT ASSIGNED!");
        }
        
        Debug.Log("=== ColorPickerUI Setup Complete ===");
    }

    /// <summary>
    /// Show the color picker and wait for player to choose
    /// </summary>
    public void ShowColorPicker(Action<CardColor> callback)
    {
        Debug.Log("==================");
        Debug.Log("SHOWING COLOR PICKER FOR WILD CARD!");
        Debug.Log($"ColorPickerPanel is null: {colorPickerPanel == null}");
        
        // Tell player to choose a color
        if (TurnIndicatorUI.Instance != null)
        {
            TurnIndicatorUI.Instance.ShowColorChoice();
        }
        
        if (colorPickerPanel != null)
        {
            Debug.Log($"Panel was active: {colorPickerPanel.activeSelf}");
            colorPickerPanel.SetActive(true);
            Debug.Log($"Panel is now active: {colorPickerPanel.activeSelf}");
            Debug.Log($"Panel name: {colorPickerPanel.name}");
            onColorSelected = callback;
        }
        else
        {
            Debug.LogError("COLOR PICKER PANEL IS NOT ASSIGNED IN INSPECTOR!");
            Debug.LogError("Please assign the ColorPickerPanel GameObject to the ColorPickerUI script!");
            // Fallback to random color
            CardColor randomColor = (CardColor)UnityEngine.Random.Range(0, 4);
            tempColor = randomColor;
            pile.startAnimation(tempColor);
            Debug.LogWarning($"Using random color as fallback: {randomColor}");
            callback?.Invoke(randomColor);
        }
        Debug.Log("==================");
    }

    /// <summary>
    /// Called when player clicks a color button
    /// </summary>
    private void SelectColor(CardColor color)
    {
        Debug.Log($"Player selected color: {color}");
        
        // Hide the panel
        if (colorPickerPanel != null)
        {
            colorPickerPanel.SetActive(false);
        }
        
        // Return to normal turn indicator
        if (TurnIndicatorUI.Instance != null)
        {
            TurnIndicatorUI.Instance.ShowPlayerTurn();
        }
        pile.startAnimation(color);
        // Invoke the callback
        onColorSelected?.Invoke(color);
        onColorSelected = null;
    }

    public CardColor getColor()
    {
        return tempColor;
    }
}
