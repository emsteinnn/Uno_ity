# ⏰ TIMER & 📚 TUTORIAL SETUP GUIDE

## 🎯 WHAT YOU'LL CREATE:
1. **2-Minute Timer** in corner of screen (changes color as time runs out)
2. **Tutorial Popup** that shows on first game launch (6 pages explaining how to play)

---

## ⏰ PART 1: SETUP THE 2-MINUTE TIMER

### Step 1: Create Timer UI in Game Scene
1. Open your **Game** scene in Unity
2. In the **Hierarchy**, find your Canvas
3. Right-click on **Canvas** → `UI → Text - TextMeshPro`
4. Rename it to **"TimerText"**

### Step 2: Position the Timer
With **TimerText** selected:
1. In **Inspector**, find the **Rect Transform** component
2. Click the **Anchor Preset** (square icon top-left of Rect Transform)
3. Hold **Shift + Alt** and click **Top Right** corner
   - This anchors the text to the top-right corner

4. Set these values:
   - **Pos X:** -150 (moves it left from right edge)
   - **Pos Y:** -50 (moves it down from top)
   - **Width:** 200
   - **Height:** 80

### Step 3: Style the Timer Text
With **TimerText** selected:
1. Find **TextMeshPro - Text (UI)** component
2. Set these properties:
   - **Text:** "02:00" (placeholder)
   - **Font Size:** 48 (or bigger for visibility)
   - **Alignment:** Center/Middle
   - **Color:** White
   - **Font Style:** Bold (optional)
   - **Outline:** Add black outline for better visibility
     - Expand **Extra Settings**
     - Check **Enable** under Outline
     - Set **Outline Color** to Black
     - Set **Thickness** to 0.2

### Step 4: Create GameTimer GameObject
1. In **Hierarchy**, right-click → `Create Empty`
2. Rename it to **"GameTimer"**
3. Select **GameTimer**
4. Inspector → `Add Component` → Search "GameTimer"
5. The **GameTimer.cs** script will attach

### Step 5: Link Timer Text to GameTimer
With **GameTimer** selected in Hierarchy:
1. In Inspector, find the **Game Timer (Script)** component
2. You'll see these fields:
   - **Total Time:** 120 (already set to 2 minutes!)
   - **Timer Active:** ✅ Checked
   - **Timer Text:** Empty

3. **Drag TimerText** from Hierarchy into the **Timer Text** field

### Step 6: Test the Timer!
1. Press **Play**
2. You should see "02:00" in the top-right corner
3. Watch it countdown:
   - **White** for most of the time
   - **Yellow** at 30 seconds
   - **Red** at 10 seconds
4. When timer reaches 0:00:
   - It shows "TIME'S UP!"
   - Whoever has fewer cards wins
   - Win/Lose screen appears automatically

---

## 📚 PART 2: SETUP THE TUTORIAL (HOW TO PLAY)

### Step 1: Create Tutorial Panel
1. In **Game** scene (or Menu scene if you want it before game starts)
2. Right-click **Canvas** → `UI → Panel`
3. Rename it to **"TutorialPanel"**

### Step 2: Setup Tutorial Panel Background
With **TutorialPanel** selected:
1. Make it fill the screen:
   - **Rect Transform** → Click anchor preset
   - Hold **Shift + Alt** → Click center box (stretch to fill)
   - Set all positions to 0

2. Style the panel:
   - **Image** component
   - **Color:** Black with alpha 200 (semi-transparent)
   - This creates a darkened overlay

### Step 3: Create Tutorial Content Container
1. Right-click **TutorialPanel** → `UI → Panel`
2. Rename to **"ContentPanel"**
3. Position in center of screen:
   - **Width:** 800
   - **Height:** 600
   - **Pos X:** 0
   - **Pos Y:** 0
4. Style:
   - **Color:** Dark gray or dark blue (R:30, G:30, B:50)
   - Gives it a nice card-like appearance

### Step 4: Add Tutorial Text
1. Right-click **ContentPanel** → `UI → Text - TextMeshPro`
2. Rename to **"TutorialText"**
3. Configure:
   - **Rect Transform:**
     - Stretch to fill most of panel (leave room for buttons)
     - Width: 700
     - Height: 450
     - Pos Y: 30 (slightly above center)
   - **TextMeshPro:**
     - **Font Size:** 28-32
     - **Alignment:** Left/Top
     - **Color:** White
     - **Text:** "Welcome to UNO!" (placeholder)
     - **Wrapping:** Enabled

### Step 5: Add Page Indicator
1. Right-click **ContentPanel** → `UI → Text - TextMeshPro`
2. Rename to **"PageIndicator"**
3. Position at bottom:
   - **Pos Y:** -250
   - **Width:** 150
   - **Height:** 40
4. Style:
   - **Text:** "1 / 6"
   - **Font Size:** 20
   - **Alignment:** Center
   - **Color:** Light gray

### Step 6: Add Next Button
1. Right-click **ContentPanel** → `UI → Button - TextMeshPro`
2. Rename to **"NextButton"**
3. Position at bottom-right:
   - **Pos X:** 200
   - **Pos Y:** -250
   - **Width:** 150
   - **Height:** 50
4. Configure button text:
   - Expand **NextButton** in Hierarchy
   - Select **Text (TMP)** child
   - Change text to: "Next"
   - Font size: 24

### Step 7: Add Skip Button
1. Right-click **ContentPanel** → `UI → Button - TextMeshPro`
2. Rename to **"SkipButton"**
3. Position at bottom-left:
   - **Pos X:** -200
   - **Pos Y:** -250
   - **Width:** 150
   - **Height:** 50
4. Configure button text:
   - Select child **Text (TMP)**
   - Change text to: "Skip"
   - Font size: 24
5. Optional styling:
   - Change button **Color** to red/orange to show it skips

### Step 8: Create TutorialManager GameObject
1. Right-click in **Hierarchy** → `Create Empty`
2. Rename to **"TutorialManager"**
3. Select it
4. Inspector → `Add Component` → Search "TutorialManager"

### Step 9: Link Everything to TutorialManager
With **TutorialManager** selected:
1. In Inspector, find **Tutorial Manager (Script)**
2. Drag these objects from Hierarchy into the fields:
   - **Tutorial Panel** ← Drag TutorialPanel
   - **Tutorial Text** ← Drag TutorialText
   - **Next Button** ← Drag NextButton
   - **Skip Button** ← Drag SkipButton
   - **Page Indicator** ← Drag PageIndicator

### Step 10: Test the Tutorial!
1. **Important:** Delete PlayerPrefs first to see tutorial:
   - Top menu: `Edit → Clear All PlayerPrefs`
   - This resets the "tutorial shown" flag

2. Press **Play**
3. Tutorial should appear automatically!
4. Click **Next** to go through 6 pages:
   - Page 1: Welcome
   - Page 2: How to play basics
   - Page 3: Special cards explanation
   - Page 4: UNO button
   - Page 5: Drawing cards
   - Page 6: Winning conditions

5. Last page shows **"Start Game!"** instead of "Next"
6. **Skip** button closes tutorial immediately

---

## 🎨 OPTIONAL: STYLING IMPROVEMENTS

### Make Tutorial Look Professional:
1. **Add a title bar:**
   - Right-click ContentPanel → `UI → Panel`
   - Rename "TitleBar"
   - Position at top
   - Color: Darker than content panel
   - Add TextMeshPro: "HOW TO PLAY UNO"

2. **Add icons/images:**
   - Import card images
   - Add them to tutorial pages explaining special cards

3. **Button hover effects:**
   - Select each button
   - In **Button** component
   - Configure **Transition** → Color Tint
   - Set **Highlighted Color** to lighter version

---

## ⚙️ HOW IT ALL WORKS

### Timer System:
- **Starts automatically** when game scene loads
- **Counts down from 2:00 to 0:00**
- **Color changes:**
  - White (normal)
  - Yellow (30 seconds left - warning)
  - Red (10 seconds left - urgent!)
- **When timer hits 0:**
  - Game automatically ends
  - Compares player cards vs AI cards
  - Whoever has FEWER cards wins
  - Win/Lose screen pops up

### Tutorial System:
- **Shows ONCE** on first game launch
- Uses **PlayerPrefs** to remember if shown
- **6 pages** of instructions
- Players can:
  - Click **Next** to go through pages
  - Click **Skip** to close immediately
- **Starts game** after last page

### To Show Tutorial Again:
In Unity Editor:
- `Edit → Clear All PlayerPrefs`
- Or add a "Show Tutorial" button in your Options menu

---

## 🎯 RUBRIC POINTS EARNED

✅ **Tutorial (4 points)** - "Explain how to play using a scene"
✅ **Timer (2 points)** - 2-minute countdown timer
✅ **UI Customization (2 points)** - Styled timer and tutorial panels

**Total: 8 points from these two features alone!**

---

## 🐛 TROUBLESHOOTING

### "Timer not showing"
- Check that TimerText is assigned in GameTimer Inspector
- Check that TimerText is enabled (not deactivated)
- Check that Canvas is set to "Screen Space - Overlay"

### "Timer shows 00:00 immediately"
- Check that **Total Time** is set to 120 in GameTimer
- Check that **Timer Active** is checked

### "Tutorial not appearing"
- Clear PlayerPrefs: `Edit → Clear All PlayerPrefs`
- Check all UI elements are assigned in TutorialManager
- Check that TutorialPanel is active in Hierarchy initially
- Press Play again

### "Tutorial appears every time"
- This is normal in Unity Editor during testing
- Build the game to test proper behavior
- Or check that PlayerPrefs.SetInt is being called

### "Can't click tutorial buttons"
- Check that Canvas has **Graphic Raycaster** component
- Check that **Event System** exists in scene
- Check that buttons aren't behind other UI

---

## 📝 FINAL CHECKLIST

Timer Setup:
- [ ] TimerText created in Canvas
- [ ] TimerText positioned in top-right corner
- [ ] GameTimer GameObject created
- [ ] GameTimer script attached
- [ ] TimerText linked to GameTimer
- [ ] Tested countdown and color changes
- [ ] Tested game ending when timer reaches 0

Tutorial Setup:
- [ ] TutorialPanel created
- [ ] ContentPanel created
- [ ] TutorialText added
- [ ] NextButton added
- [ ] SkipButton added
- [ ] PageIndicator added
- [ ] TutorialManager GameObject created
- [ ] All UI elements linked to TutorialManager
- [ ] Tested all 6 tutorial pages
- [ ] Tested Skip button
- [ ] Verified tutorial only shows once

---

## 🎮 YOU'RE DONE!

Your game now has:
1. ⏰ **2-minute timer** that determines winner if time runs out
2. 📚 **Tutorial system** that teaches players how to play
3. 🎨 **Professional UI** with color-coded warnings

Test it thoroughly and enjoy your extra rubric points! 🎉
