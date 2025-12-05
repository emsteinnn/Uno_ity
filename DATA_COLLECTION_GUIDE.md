# 📊 GAME DATA COLLECTION SYSTEM

## 🎯 WHAT THIS COLLECTS:

### Player Information:
1. ✅ Player name
2. ✅ Player grade/class
3. ✅ Session timestamp

### Game Outcome:
4. ✅ Whether they won or lost
5. ✅ Winner (Player or AI)
6. ✅ How long it took to win (game duration in seconds)
7. ✅ End reason (Cards Depleted, Timer Expired, Quit)

### Card Statistics:
8. ✅ Player's final card count
9. ✅ AI's final card count  
10. ✅ Maximum cards held (both players)
11. ✅ Total cards played (both players)
12. ✅ Total cards drawn (both players)

### Special Actions:
13. ✅ Wild cards played
14. ✅ Wild Draw Fours played
15. ✅ Draw Twos played
16. ✅ Skips played
17. ✅ Reverses played
18. ✅ Whether player called UNO
19. ✅ Whether player caught AI not calling UNO

### AI Decision Tree Data:
20. ✅ **Every AI decision** with:
    - Turn number
    - What card was on top
    - How many cards AI had
    - What card AI played (or if they drew)
    - **WHY they made that choice**
    - What other cards AI had available

### Performance Metrics:
21. ✅ Average player turn time
22. ✅ Average AI turn time
23. ✅ Total number of turns
24. ✅ Difficulty level (Easy/Normal/Hard)

### Progression Data:
25. ✅ Tutorial completion status
26. ✅ All achievements unlocked

---

## 📁 WHERE DATA IS SAVED:

### Location:
```
/Users/emilysteinmetz/uno-ity/GameData/
├── GameSession_2025-11-04_15-30-45_Player.json
├── GameSession_2025-11-04_15-45-12_Emily.json
├── GameSession_2025-11-04_16-00-03_Alex.json
└── MasterLog.txt (all sessions combined)
```

### File Format:
Each game saves as a **JSON file** with this structure:

```json
{
  "sessionId": "abc123-def456-ghi789",
  "playerName": "Emily",
  "playerGrade": "CS 4423",
  "timestamp": "2025-11-04T15:30:45",
  
  "playerWon": true,
  "winner": "Player",
  "gameDuration": 127.5,
  "endReason": "Cards Depleted",
  
  "playerFinalCardCount": 0,
  "aiFinalCardCount": 3,
  "playerMaxCards": 12,
  "aiMaxCards": 10,
  
  "wildCardsPlayed": 3,
  "wildDrawFoursPlayed": 1,
  "drawTwosPlayed": 2,
  "skipsPlayed": 4,
  "reversesPlayed": 2,
  "playerCalledUno": true,
  "playerCaughtAI": false,
  
  "aiDecisions": [
    {
      "turnNumber": 2,
      "topCard": "Red 7",
      "aiHandSize": 7,
      "cardPlayed": "Red Skip",
      "reason": "AI Played Card",
      "availableCards": ["Red Skip", "Blue 3", "Green 7", ...]
    },
    {
      "turnNumber": 4,
      "topCard": "Blue 5",
      "aiHandSize": 6,
      "cardPlayed": null,
      "reason": "No Match - Drew Card",
      "availableCards": ["Red 2", "Yellow 8", "Green Skip", ...]
    }
  ],
  
  "difficultyLevel": "Normal",
  "averagePlayerTurnTime": 8.3,
  "averageAITurnTime": 1.0,
  "totalTurns": 24,
  
  "tutorialCompleted": true,
  "achievementsUnlocked": ["First Victory", "Speed Demon", "UNO Master"]
}
```

---

## 🔧 UNITY SETUP:

### Step 1: Create GameDataCollector GameObject

1. **In your Game scene:**
   - Right-click Hierarchy → `Create Empty`
   - Rename to **"GameDataCollector"**

2. **Add the script:**
   - Select GameDataCollector
   - Inspector → `Add Component`
   - Search "GameDataCollector"

3. **Configure settings:**
   - **Collect Data:** ✅ Checked (enable data collection)
   - **Data Folder Path:** "GameData" (folder name in project root)

### Step 2: Create Player Name/Grade Input (Optional)

If you want to collect specific player names and grades, create an input form at the start of your game:

1. **In Menu scene**, add:
   - InputField for Player Name
   - InputField for Grade/Class
   - "Start Game" button

2. **Save to PlayerPrefs:**
   ```csharp
   PlayerPrefs.SetString("PlayerName", nameInput.text);
   PlayerPrefs.SetString("PlayerGrade", gradeInput.text);
   ```

3. **Or use default values:**
   - If no input, it uses "Player" and "Unknown"

---

## 📊 ADDITIONAL METRICS SUGGESTED:

Beyond your original 5 questions, I've added these valuable metrics:

### Gameplay Quality:
- **Special cards usage** - Shows strategy sophistication
- **Turn timing** - Measures player engagement and decision speed
- **UNO calling** - Tests attention and rule following
- **AI catching** - Tests vigilance and quick reflexes

### Learning Assessment:
- **Tutorial completion** - Did they read instructions?
- **Achievement progress** - What gameplay patterns emerged?
- **Max cards held** - Measures difficulty moments
- **Draw frequency** - Shows strategic vs. forced draws

### AI Analysis:
- **Complete decision tree** - Every choice AI made and why
- **Available options** - What alternatives AI had
- **Success rate** - How often AI won at each difficulty

---

## 📈 HOW TO ANALYZE DATA:

### 1. Individual Session Analysis
Open any JSON file to see:
- How that specific game played out
- What decisions AI made
- Player performance metrics

### 2. Batch Analysis (Python/Excel)
Use the MasterLog.txt or combine all JSON files:

```python
import json
import glob

# Load all game sessions
sessions = []
for file in glob.glob("GameData/*.json"):
    with open(file) as f:
        sessions.append(json.load(f))

# Calculate statistics
total_games = len(sessions)
player_wins = sum(1 for s in sessions if s["playerWon"])
win_rate = player_wins / total_games * 100

print(f"Win Rate: {win_rate}%")
print(f"Average Game Duration: {sum(s['gameDuration'] for s in sessions) / total_games}s")
```

### 3. Key Insights to Look For:

**Player Performance:**
- Win rate vs. AI difficulty
- Average game duration for wins vs. losses
- Correlation between turn speed and success
- UNO calling accuracy

**AI Behavior:**
- Most common AI decisions
- Success rate of different strategies
- Card choices in specific situations
- Difficulty balance (is Hard too hard?)

**Engagement Metrics:**
- Tutorial completion rate
- Achievement unlock rate
- Special card usage patterns
- Player attention (catching AI)

---

## 🎓 RESEARCH QUESTIONS ANSWERED:

Your original questions + enhanced data:

| Question | Data Collected | Analysis Method |
|----------|----------------|-----------------|
| 1. Do they win? | `playerWon`, `winner` | Win rate percentage |
| 2. Card count at timer end | `playerFinalCardCount`, `aiFinalCardCount` | Average, min, max |
| 3. Decision tree | `aiDecisions[]` with complete history | Pattern analysis |
| 4. Name & Grade | `playerName`, `playerGrade` | Group by demographics |
| 5. Time to win | `gameDuration` | Average win time, fastest win |

**Additional insights:**
- **Difficulty impact:** Compare win rates across Easy/Normal/Hard
- **Learning curve:** Track improvement across multiple sessions
- **Strategic depth:** Analyze special card usage patterns
- **Engagement:** Measure attention via UNO catching success rate

---

## 🔍 EXAMPLE USE CASES:

### For Your Project Report:
"We collected data from 50 gameplay sessions. Players won 65% of games on Normal difficulty, with an average game duration of 142 seconds. Analysis of AI decision trees revealed that players struggled most when AI had 3+ cards remaining."

### For Balancing:
"Data shows players win only 15% on Hard difficulty. We analyzed AI decisions and found the 0.5s thinking time + optimal strategy was too challenging. We recommend 1.0s for Hard mode."

### For User Research:
"Tutorial completion correlated strongly with win rate (85% vs. 42%). Players who caught AI not calling UNO had 23% higher engagement scores based on turn timing data."

---

## ⚙️ CONFIGURATION OPTIONS:

### Disable Data Collection:
Uncheck "Collect Data" in GameDataCollector Inspector

### Change Save Location:
Edit "Data Folder Path" field
- "GameData" → saves to project root
- "Assets/Data" → saves inside Unity project
- "~/Desktop/UNOData" → saves to desktop

### Privacy Notes:
- No personal information collected beyond optional name/grade
- All data stored locally on your computer
- No network transmission
- Easy to delete (just delete GameData folder)

---

## 🐛 TROUBLESHOOTING:

### "No data files generated"
- Check "Collect Data" is enabled
- Check Console for "[Data Collection]" messages
- Verify GameDataCollector exists in scene
- Play a complete game (don't quit early)

### "Permission denied" error
- GameData folder may be read-only
- Try changing Data Folder Path
- Run Unity as administrator (Windows)

### "AI decisions list is empty"
- Make sure GameController is calling RecordAIDecision()
- Check that GameDataCollector.Instance is not null
- Verify AI actually took turns (didn't win in 1 turn)

---

## ✅ TESTING CHECKLIST:

- [ ] GameDataCollector exists in Game scene
- [ ] "Collect Data" is checked
- [ ] Play a complete game
- [ ] Check Console for "[Data Collection] Saved to: ..." message
- [ ] Verify GameData folder created in project root
- [ ] Open a JSON file - verify it has data
- [ ] Check MasterLog.txt exists
- [ ] Play multiple games - verify new files created
- [ ] Verify AI decisions list has entries
- [ ] Check all metrics are non-zero

---

## 🎉 YOU'RE DONE!

Your game now automatically collects comprehensive data on:
- ✅ Every gameplay session
- ✅ Every AI decision and why
- ✅ Player performance metrics
- ✅ Learning and engagement patterns

Perfect for:
- 📊 Project reports with data-driven insights
- 🎮 Game balancing based on real play data
- 📈 Research on AI decision-making
- 🏆 Understanding player behavior patterns

The data will help you write an amazing final report with actual evidence! 🎓
