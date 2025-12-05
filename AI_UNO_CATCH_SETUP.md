# 🤖 AI CARD COUNT & UNO CATCH SYSTEM

## 🎯 WHAT THIS ADDS:

### 1. **AI Card Count Display**
- Always see how many cards the AI has (like real UNO)
- Shows in corner of screen: "AI Cards: 5"

### 2. **AI UNO System (Fair & Balanced)**
- AI has 20% chance to "forget" calling UNO (adjustable!)
- When AI forgets, a **"CALL UNO!"** button appears
- You have **3 seconds** to catch the AI
- If you catch them, AI draws 1 penalty card!

### 3. **How It's Fair:**
- **80% of the time:** AI calls UNO automatically (it's a computer)
- **20% of the time:** AI "forgets" and you can catch them
- This balances the fact that humans can forget but computers don't

---

## 📋 STEP-BY-STEP UNITY SETUP

### Step 1: Create AI Card Count Display

1. **Open your Game scene**
2. In Hierarchy, find your **Canvas**

3. **Create the card count text:**
   - Right-click Canvas → `UI → Text - TextMeshPro`
   - Rename to **"AICardCountText"**

4. **Position it** (top-left corner):
   - Select AICardCountText
   - **Rect Transform:**
     - Click **Anchor Preset** → Hold Shift+Alt → Click **Top Left**
     - **Pos X:** 150 (moves right from left edge)
     - **Pos Y:** -50 (moves down from top)
     - **Width:** 200
     - **Height:** 60

5. **Style the text:**
   - **Text:** "AI Cards: 7"
   - **Font Size:** 32
   - **Alignment:** Center/Middle
   - **Color:** White
   - **Font Style:** Bold
   - **Outline:** Black (thickness: 0.2)

### Step 2: Create "Call UNO on AI" Button

1. **Create the button:**
   - Right-click Canvas → `UI → Button - TextMeshPro`
   - Rename to **"CallUnoOnAIButton"**

2. **Position it** (center of screen, appears when AI forgets):
   - **Rect Transform:**
     - Anchor: Center
     - **Pos X:** 0
     - **Pos Y:** 100
     - **Width:** 250
     - **Height:** 80

3. **Style the button:**
   - Select button's **Image** component
   - **Color:** Red (R:255, G:50, B:50) - urgent!
   - Expand **CallUnoOnAIButton** in Hierarchy
   - Select the **Text (TMP)** child
   - Change text to: **"CALL UNO!"**
   - Font size: 36
   - Font color: White
   - Bold

4. **Make it flash (optional but cool):**
   - You can add a simple animation to make it pulse
   - For now, the bright red color is enough

### Step 3: Create AIHandUI GameObject

1. **Create the manager:**
   - Right-click Hierarchy → `Create Empty`
   - Rename to **"AIHandUI"**

2. **Add the script:**
   - Select AIHandUI
   - Inspector → `Add Component`
   - Search for "AIHandUI"
   - The script will attach

3. **Link the UI elements:**
   With **AIHandUI** selected, in Inspector you'll see:

   **AI Card Count Display:**
   - **Ai Card Count Text** ← Drag **AICardCountText** here
   - **Ai Card Count Panel** ← Leave empty for now (optional)

   **Call UNO on AI Button:**
   - **Call Uno On AI Button** ← Drag **CallUnoOnAIButton** here
   - **Call Uno Time Window:** 3 (seconds to catch AI)

   **AI UNO Settings:**
   - **Ai Forget Uno Chance:** 20 (20% chance AI forgets)
     - Adjust this slider to make it easier/harder
     - 0 = AI never forgets (impossible to catch)
     - 50 = AI forgets 50% of the time (easier)
     - 100 = AI always forgets (too easy!)

### Step 4: Test It!

1. **Press Play**
2. You should see **"AI Cards: 7"** in top-left corner
3. Play cards until AI has 1 card left
4. Watch what happens:

   **Scenario A: AI Calls UNO (80% chance)**
   - AI card count text briefly shows: **"🤖 AI: UNO!"** in red
   - No button appears
   - AI can play their last card

   **Scenario B: AI Forgets (20% chance)**
   - **"CALL UNO!"** button appears in center
   - You have 3 seconds to click it!
   - If you click: **"✅ AI CAUGHT! +1 Card"**
   - AI draws 1 card, now has 2 cards
   - If you miss it: Button disappears, AI got away with it

---

## 🎮 HOW TO PLAY

### As the Player:

1. **Always watch the AI card count**
   - When it shows "AI Cards: 1", pay attention!

2. **Look for the "CALL UNO!" button**
   - If it appears, click it FAST (you have 3 seconds)
   - If you're too slow, AI gets away with it

3. **Strategy:**
   - Keep an eye on the AI card count at all times
   - When AI reaches 1 card, watch for the button
   - Quick reflexes = catch the AI = they draw a penalty card!

### The AI Behavior:

- **Most of the time (80%):** AI calls UNO automatically
  - You'll see "🤖 AI: UNO!" message
  - No way to catch them

- **Sometimes (20%):** AI "forgets" to call UNO
  - "CALL UNO!" button appears
  - You have 3 seconds to catch them
  - If caught: AI draws 1 penalty card

---

## ⚙️ CUSTOMIZATION OPTIONS

### Adjust Difficulty:

In **AIHandUI** Inspector:

1. **Ai Forget Uno Chance:**
   - **0%** = AI never forgets (impossible mode)
   - **10%** = AI rarely forgets (hard)
   - **20%** = Balanced (default)
   - **30%** = AI often forgets (easier)
   - **50%** = AI forgets half the time (very easy)

2. **Call Uno Time Window:**
   - **1 second** = Lightning reflexes needed
   - **3 seconds** = Balanced (default)
   - **5 seconds** = Easy, plenty of time

### Visual Customization:

**AI Card Count Text:**
- Change font size for visibility
- Change color (white, yellow, cyan)
- Add background panel for better contrast

**Call UNO Button:**
- Make it bigger (Width: 300, Height: 100)
- Change color (red for urgent, yellow for warning)
- Add animation (pulse, shake, glow)

---

## 🎯 RUBRIC POINTS

This feature adds to:
- ✅ **UI Customization (2 pts)** - AI card counter display
- ✅ **AI Opponent (2-4 pts)** - Enhanced AI behavior with UNO logic
- ✅ **Player Input (5 pts)** - Interactive "Call UNO" button

Plus it makes the game more fair and engaging!

---

## 🐛 TROUBLESHOOTING

### "AI card count shows 0"
- Check that AIHandUI is assigned to AICardCountText
- Check that GameController is calling UpdateAICardCount()
- Look for errors in Console

### "CALL UNO button never appears"
- AI might be lucky! Try playing more games
- Or increase **Ai Forget Uno Chance** to 50% for testing
- Check Console for "AI forgot to call UNO!" message

### "CALL UNO button doesn't work"
- Check that button is assigned in AIHandUI Inspector
- Check that EventSystem exists in scene
- Check button has Button component enabled

### "AI always forgets / never forgets"
- Check **Ai Forget Uno Chance** slider value
- 20 = 20% chance (balanced)
- Value must be between 0-100

---

## 🎓 HOW THE SYSTEM WORKS

### Behind the Scenes:

1. **Every time AI plays a card:**
   - GameController updates AIHandUI with new card count
   - AIHandUI checks if AI has exactly 1 card

2. **When AI reaches 1 card:**
   - System rolls random number (0-100)
   - If roll < aiForgetUnoChance: AI "forgets"
   - If roll >= aiForgetUnoChance: AI calls UNO

3. **If AI forgets:**
   - "CALL UNO!" button appears
   - 3-second timer starts
   - If player clicks: AI draws penalty card
   - If timer runs out: Button disappears, AI got away

4. **If AI calls UNO:**
   - Shows "🤖 AI: UNO!" message for 2 seconds
   - No button appears
   - AI can play last card on next turn

### Card Count Updates:

- **Start of game:** Shows "AI Cards: 7"
- **AI plays card:** Count updates immediately
- **AI draws card:** Count updates, UNO flag resets
- **AI forced to draw (DrawTwo/DrawFour):** Count updates, UNO flag resets

---

## 📊 BALANCING TIPS

### For Competitive Players:
- Set **Ai Forget Uno Chance: 10%** (hard)
- Set **Call Uno Time Window: 2** (quick reflexes)

### For Casual Players:
- Set **Ai Forget Uno Chance: 30%** (easier to catch)
- Set **Call Uno Time Window: 5** (plenty of time)

### For Testing:
- Set **Ai Forget Uno Chance: 100%** (AI always forgets)
- This lets you test the catch mechanic easily

---

## ✅ TESTING CHECKLIST

- [ ] AI card count displays correctly at game start (7 cards)
- [ ] AI card count updates when AI plays a card
- [ ] AI card count updates when AI draws a card
- [ ] When AI has 1 card, count shows "AI Cards: 1"
- [ ] Sometimes see "🤖 AI: UNO!" message (80% of the time)
- [ ] Sometimes see "CALL UNO!" button appear (20% of the time)
- [ ] Clicking "CALL UNO!" button works
- [ ] AI draws penalty card when caught
- [ ] Button disappears after 3 seconds if not clicked
- [ ] AI card count updates after penalty draw

---

## 🎉 YOU'RE DONE!

Now your game has:
1. ✅ **Always-visible AI card count** (fair gameplay)
2. ✅ **Balanced UNO catch system** (AI can "forget")
3. ✅ **Quick-time button** (test player reflexes)
4. ✅ **Fair penalty system** (1 card penalty)

This makes the game more strategic and engaging! The player must:
- Monitor AI card count
- Stay alert when AI has 1 card
- React quickly to catch the AI

Good luck catching that AI! 🎮🤖
