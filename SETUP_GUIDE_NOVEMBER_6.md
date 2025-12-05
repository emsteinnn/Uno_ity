# 🎯 Quick Setup Guide for New Features
## November 6, 2025 Updates

This guide shows you exactly what to do in Unity to activate the new features.

---

## ✅ Already Working (No Setup Needed!)

These features are automatically active:
- ✅ +4 last card bug fix
- ✅ Enhanced 12-page tutorial
- ✅ Timer stops on game end
- ✅ AI typewriter effect
- ✅ Enhanced JSON data collection

Just test them by playing!

---

## 🔧 Card Hover Tooltip Setup (15 minutes)

### Step 1: Create Tooltip Container (Script Holder)

1. Open **Game Scene** in Unity
2. Find your Canvas
3. Right-click Canvas → Create Empty
4. Rename to **"CardTooltipUI"** (this holds the script)
5. Keep it active - don't disable it!

### Step 2: Create Visual Panel (Child)

1. Right-click **CardTooltipUI** → UI → Panel
2. Rename to **"TooltipPanel"** (this is the visual panel)
3. Set position: Anchor = Center, Width = 400, Height = 250
4. Set color to semi-transparent black: RGB(30, 30, 30), Alpha = 230

### Step 3: Create Title Text

1. Right-click **TooltipPanel** → UI → Text - TextMeshPro
2. Rename to **"TooltipTitle"**
3. Position: Anchor Top-Stretch, Pos Y = -20, Height = 40
4. Font Size: 20, Bold, White, Center alignment

### Step 4: Create Description Text

1. Right-click **TooltipPanel** → UI → Text - TextMeshPro
2. Rename to **"TooltipDescription"**
3. Position: Anchor Top-Stretch, Pos Y = -70, Height = 120
4. Font Size: 16, White, Center alignment
5. Enable Word Wrapping

### Step 5: Add Script and Link References

1. Select **CardTooltipUI** (the parent empty GameObject)
2. Add Component → **CardTooltipUI** script
3. Drag references:
   - **Tooltip Panel** ← TooltipPanel (the child panel, NOT the parent!)
   - **Tooltip Title** ← TooltipTitle text
   - **Tooltip Description** ← TooltipDescription text
   - **Tooltip Background** ← TooltipPanel's Image component
4. Configure settings:
   - **Show Delay**: 1.0 (seconds before showing)
   - **Use Fixed Position**: ✓ (checked - keeps tooltip in same spot)
   - **Fixed Position**: X=0, Y=200 (distance from top of screen)
   - Tooltip Offset: X=0, Y=100 (only used if not using fixed position)

**CRITICAL:** Make sure "Tooltip Panel" references the CHILD panel, not the parent GameObject with the script!

### Step 6: Test It!

1. Press Play
2. Hover mouse over cards in your hand
3. Wait 1 second
4. Tooltip should appear in fixed position (near top of screen)!
5. Tooltip stays in same spot for all cards (doesn't cover your hand)

**Troubleshooting:**
- "Instance is null" error? Check CardTooltipUI GameObject (parent) is ACTIVE (checkbox checked)
- No tooltip showing? Make sure "Tooltip Panel" field references the CHILD TooltipPanel, not the parent
- "Update not running"? You probably assigned the parent to itself - reassign to child panel
- Text cut off? Increase TooltipPanel Width (try 400-500) or Height (try 250-300)
- Want tooltip to follow mouse? Uncheck "Use Fixed Position" in script settings
- Tooltip position wrong? Adjust "Fixed Position" Y value (higher = closer to top)

---

## 🎨 Make Timer More Visible (10 minutes)

### Current Setup

Your timer is in the Game scene, probably just text.

### Enhancement Steps

1. **Find Timer** in Game scene hierarchy
2. **Select Timer Text** object

3. **Add Background Panel:**
   - Right-click Timer's parent → UI → Panel
   - Rename to "TimerBackground"
   - Position it behind the timer text
   - Set color to Black with Alpha = 200 (semi-transparent)
   - Size: Width = 150, Height = 60

4. **Move Timer Text:**
   - Make Timer Text a child of TimerBackground
   - Center it within the background

5. **Increase Timer Size:**
   - Select Timer Text
   - Font Size: 36 → 48 (or larger!)
   - Bold: ✓ (check it)

6. **Add Border (Optional):**
   - Select TimerBackground
   - Add Component → Outline
   - Effect Color: White or Yellow
   - Effect Distance: 2, 2

### Result:
```
╔══════════════╗
║   01:30      ║  ← White/Yellow text, size 48
╚══════════════╝  ← Black background, semi-transparent
```

**Much more noticeable!**

---

## 📝 Updated Data Collection Fields

### What Changed:

Old fields → New fields:
- `playerName` → `firstName` + `lastNameInitial`
- `playerGrade` → `gradeLevel`
- `gameDuration` → `timeTaken`
- `playerWon` → `didPlayerBeatAI`
- (NEW) `playerDecisionTree`

### How to Use:

In `GameController.cs Start()` method, the data collection already happens:

```csharp
// Currently uses:
string playerName = PlayerPrefs.GetString("PlayerName", "Player");
string playerGrade = PlayerPrefs.GetString("PlayerGrade", "Unknown");
GameDataCollector.Instance.StartNewSession(playerName, playerGrade);
```

**To capture player info:**

1. Add a UI input screen before game starts
2. Ask for: Full Name, Grade Level
3. Save with PlayerPrefs
4. Data collector automatically splits name

**Example:**
```csharp
// In a pre-game menu:
PlayerPrefs.SetString("PlayerName", "Emily Steinmetz"); // Auto-splits to Emily + S
PlayerPrefs.SetString("PlayerGrade", "Senior");
```

**Result JSON:**
```json
{
  "firstName": "Emily",
  "lastNameInitial": "S",
  "gradeLevel": "Senior",
  "timeTaken": 87.5,
  "didPlayerBeatAI": true
}
```

---

## 🧪 Testing Checklist

### Tutorial (Test in Play Mode)

- [ ] Delete PlayerPrefs to reset tutorial
- [ ] Start game, tutorial appears
- [ ] 12 pages total (not 7)
- [ ] Page 2 explains ALL UI components
- [ ] Pages 4-9 show individual card types
- [ ] Page 10 explains UNO button
- [ ] Page 11 explains decision tree
- [ ] All text readable and clear

### Tooltips (Test in Play Mode)

- [ ] Hover over a card in your hand
- [ ] Wait 0.3 seconds
- [ ] Tooltip appears near mouse
- [ ] Shows card name and description
- [ ] Background color matches card color
- [ ] Move mouse away, tooltip disappears
- [ ] Try all card types (Skip, Reverse, +2, Wild, etc.)

### AI Typewriter (Test in Play Mode)

- [ ] Wait for AI's turn
- [ ] Watch decision text appear character-by-character
- [ ] "Step 1, 2, 3" appears gradually
- [ ] Final decision shows with reason
- [ ] Text is readable (not too fast)
- [ ] Slower than before

### Timer Stop (Test in Play Mode)

- [ ] Play until someone wins
- [ ] Timer stops immediately
- [ ] Timer doesn't continue counting

### Bug Fix (Test in Play Mode)

- [ ] Get down to 1 card
- [ ] Play a Wild Draw Four (+4) as last card
- [ ] Game ends immediately
- [ ] You don't draw 4 cards!
- [ ] You WIN!

### Data Collection (Check Files)

- [ ] Play a complete game
- [ ] Go to /uno-ity/GameData/ folder
- [ ] Find newest JSON file
- [ ] Open it
- [ ] Check for: firstName, lastNameInitial, gradeLevel, timeTaken, didPlayerBeatAI
- [ ] Verify data is correct

---

## ⚠️ Common Issues

### "CardTooltipUI Instance is null"
**Solution:** Make sure CardTooltipPanel GameObject is in the Game scene (not Menu scene)

### "Tooltip doesn't show"
**Solution:** 
1. Check CardTooltipPanel starts hidden (unchecked in Inspector)
2. Verify CardTooltipUI script has all references linked
3. Check Show Delay isn't too high

### "AI text still instant"
**Solution:** Check AIVisualizationUI settings:
- Typewriter Speed: 0.05 (lower = slower)
- Step Delay: 0.8

### "Tutorial still 7 pages"
**Solution:** 
1. Check you saved TutorialManager.cs
2. Verify Unity recompiled (check bottom-right for spinning icon)
3. Delete PlayerPrefs: Edit → Clear All PlayerPrefs

### "Data fields still old names"
**Solution:**
1. Delete old JSON files in GameData/
2. Play new game
3. Check new JSON file for updated field names

---

## 🎯 Priority Order

**Do these first:**
1. ✅ Test bug fixes (already working)
2. ✅ Test tutorial (already working)
3. ✅ Test AI typewriter (already working)
4. 🔧 Setup card tooltips (15 min)
5. 🎨 Make timer more visible (10 min)

**Do later:**
- Wild card color animation (needs more code)
- Build AI scene improvements (needs scene work)
- Button aesthetic updates (needs art assets)

---

## 💡 Tips

1. **Test incrementally** - Test each feature as you set it up
2. **Save often** - Save Unity scene after each change
3. **Check console** - Look for errors or warnings
4. **Use Debug.Log** - Add your own logs to track behavior
5. **Git commit** - Commit after each working feature

---

**Questions?** Check the detailed guides:
- VISUAL_UI_SETUP_GUIDE.md - Comprehensive UI setup
- NOVEMBER_6_UPDATE_SUMMARY.md - Complete change list
- DATA_COLLECTION_GUIDE.md - Data collection details

---

**Good luck! 🎮🃏**
