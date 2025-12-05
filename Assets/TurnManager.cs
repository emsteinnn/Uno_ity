using System.Collections;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;
    public float turnTimeout = 120f; // 2 minutes
    public float unoWindow = 5f;     // seconds

    // Track active UNO window coroutines to prevent duplicates
    private Coroutine playerUnoCoroutine = null;
    private Coroutine aiUnoCoroutine = null;

    void Awake()
    {
        Instance = this;
    }

    public IEnumerator UnoWindow(Player p)
    {
        float t = unoWindow;
        p.UnoPressed = false;
        Debug.Log($"{p.Name} has {unoWindow} seconds to press UNO!");
        
        while (t > 0f)
        {
            t -= Time.deltaTime;
            yield return null;
            
            // If player no longer has 1 card, cancel the penalty
            if (p.Hand.Count != 1)
            {
                Debug.Log($"{p.Name} UNO window cancelled - no longer has 1 card (now has {p.Hand.Count})");
                
                // Clear the coroutine reference
                if (p.IsAI)
                    aiUnoCoroutine = null;
                else
                    playerUnoCoroutine = null;
                    
                yield break;
            }
            
            if (p.UnoPressed)
            {
                Debug.Log($"{p.Name} successfully called UNO!");
                
                // Clear the coroutine reference
                if (p.IsAI)
                    aiUnoCoroutine = null;
                else
                    playerUnoCoroutine = null;
                    
                yield break;
            }
        }
        
        // Only apply penalty if they still have exactly 1 card
        if (p.Hand.Count == 1)
        {
            Debug.Log($"{p.Name} failed to call UNO – drawing 2 penalty cards!");
            p.DrawCard(DeckManager.Instance.deck, 2);
        }
        
        // Clear the coroutine reference when finished
        if (p.IsAI)
            aiUnoCoroutine = null;
        else
            playerUnoCoroutine = null;
    }

    // Public method to start UNO window - prevents duplicate coroutines
    public void StartUnoWindow(Player p)
    {
        // Check if player has exactly 1 card
        if (p.Hand.Count != 1)
        {
            return;
        }

        // Check if coroutine is already running for this player
        if (p.IsAI)
        {
            if (aiUnoCoroutine != null)
            {
                Debug.Log($"UNO window already active for {p.Name}, not starting duplicate");
                return;
            }
            aiUnoCoroutine = StartCoroutine(UnoWindow(p));
        }
        else
        {
            if (playerUnoCoroutine != null)
            {
                Debug.Log($"UNO window already active for {p.Name}, not starting duplicate");
                return;
            }
            playerUnoCoroutine = StartCoroutine(UnoWindow(p));
        }
    }

    // Method to force-stop UNO windows (if needed)
    public void StopAllUnoWindows()
    {
        if (playerUnoCoroutine != null)
        {
            StopCoroutine(playerUnoCoroutine);
            playerUnoCoroutine = null;
        }
        if (aiUnoCoroutine != null)
        {
            StopCoroutine(aiUnoCoroutine);
            aiUnoCoroutine = null;
        }
    }
}
