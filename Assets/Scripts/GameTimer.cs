using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Game timer with countdown - acts as environmental hazard
/// Earns: Environmental Hazards (2 points!) - Time pressure forces quick decisions
/// </summary>
public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;

    [Header("Timer Settings")]
    public float totalTime = 120f; // 120 seconds (2 minutes)
    public bool timerActive = true;

    [Header("UI References")]
    public TextMeshProUGUI timerText;

    private float timeRemaining;
    private bool isRunning = false;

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
    }

    void Start()
    {
        if (timerActive)
        {
            StartTimer();
        }
    }

    public void StartTimer()
    {
        timeRemaining = totalTime;
        isRunning = true;
        UpdateTimerDisplay();
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    public void ResumeTimer()
    {
        isRunning = true;
    }

    void Update()
    {
        if (!isRunning) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            isRunning = false;
            OnTimerEnd();
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Change color when time is running out
        if (timeRemaining <= 10f)
        {
            timerText.color = Color.red;
        }
        else if (timeRemaining <= 30f)
        {
            timerText.color = Color.yellow;
        }
        else
        {
            timerText.color = Color.white;
        }
    }

    private void OnTimerEnd()
    {
        Debug.Log("==================");
        Debug.Log("TIME'S UP!");
        Debug.Log("==================");

        if (timerText != null)
        {
            timerText.text = "TIME'S UP!";
            timerText.color = Color.red;
        }

        // Determine winner based on who has fewer cards
        if (GameController.Instance != null)
        {
            if(GameController.Instance.tutorialMode==true)
            {
                GameController.Instance.HandleTutorialWin();
            }

            Player player = GameController.Instance.player;
            Player ai = GameController.Instance.ai;

            if (player.Hand.Count < ai.Hand.Count)
            {
                Debug.Log("Player wins by having fewer cards!");
                GameController.Instance.EndGame(player);
            }
            else if (ai.Hand.Count < player.Hand.Count)
            {
                Debug.Log("AI wins by having fewer cards!");
                GameController.Instance.EndGame(ai);
            }
            else
            {
                Debug.Log("It's a tie! AI wins by default.");
                GameController.Instance.EndGame(ai);
            }
        }
    }

    public float GetTimeRemaining()
    {
        return timeRemaining;
    }

    public float GetElapsedTime()
    {
        return totalTime - timeRemaining;
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
