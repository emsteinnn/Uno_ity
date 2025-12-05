# STEP-BY-STEP IMPLEMENTATION GUIDE
## Adding Custom Cursor, Audio, Difficulty, and Layout Groups

---

## 🎯 PART 1: CUSTOM CURSOR (1 point)

### Step 1: Import Your Cursor Image
1. In Unity, find your **Project** window (bottom panel)
2. Navigate to `Assets/Sprite Assets/` (or create a folder called "Cursors")
3. **Drag your cursor image file** from your computer into this folder
4. The image will import automatically

### Step 2: Configure Cursor Image
1. Click on your cursor image in the Project window
2. In the **Inspector** (right panel), change these settings:
   - **Texture Type:** `Cursor`
   - **Max Size:** 128 or 256 (depends on your image size)
   - Click **Apply**

### Step 3: Setup Custom Cursor GameObject
1. In your **Game** scene (or Menu scene - it persists across scenes):
   - Right-click in Hierarchy → `Create Empty`
   - Rename it to **"CustomCursor"**

2. Select **CustomCursor**, then:
   - Inspector → `Add Component` → Search "CustomCursor"
   - It will attach the `CustomCursor.cs` script

3. **Assign your cursor image:**
   - With **CustomCursor** selected in Hierarchy
   - In Inspector, find the **CustomCursor (Script)** component
   - Drag your cursor image from Project window into the **Cursor Texture** field

4. **Set Hotspot** (click point):
   - If your cursor's click point is at the **top-left corner**: Leave `Cursor Hotspot` at (0, 0)
   - If your cursor's click point is at the **center**: Set to half the image size (e.g., 16, 16 for a 32x32 image)
   - If your cursor's click point is at the **tip** (like an arrow): Adjust accordingly (e.g., 0, 0 for top-left)

### Step 4: Test
- Press Play
- Your custom cursor should appear!
- If not, check Console for warnings

---

## 🔊 PART 2: AUDIO SYSTEM (3 points REQUIREMENT)

### Step 1: Import Your Audio Files
1. In Unity Project window, create a folder: `Assets/Audio/`
2. Create subfolders:
   - `Assets/Audio/Music/`
   - `Assets/Audio/SFX/`

3. **Drag all your audio files** into these folders:
   - **Music** → Background music (optional)
   - **SFX** → Sound effects

### Step 2: Configure Audio Files
For each audio file:
1. Click on it in Project window
2. Inspector settings:
   - **Load Type:** `Decompress On Load` (for short SFX)
   - **Preload Audio Data:** Checked
   - Click **Apply**

### Step 3: Setup AudioManager
1. In **Game** scene (or Menu - it persists):
   - Right-click Hierarchy → `Create Empty`
   - Rename to **"AudioManager"**

2. Select **AudioManager**, add the script:
   - Inspector → `Add Component` → Search "AudioManager"

3. **Assign your audio clips:**
   With **AudioManager** selected, in Inspector you'll see fields for:

   **Music Clips:**
   - Menu Music (optional)
   - Game Music (optional)

   **SFX Clips (drag from Project window):**
   - **Card Play Sound** ← Your generic card sound
   - **Card Draw Sound** ← Draw card sound
   - **Skip Reverse Sound** ← Special card sound
   - **Wild Card Sound** ← Wild card sound
   - **Uno Button Sound** ← UNO! sound
   - **Win Sound** ← Victory sound
   - **Lose Sound** ← Defeat sound
   - **Button Click Sound** ← UI button sound

### Step 4: Audio Clip Suggestions
If you don't have specific sounds yet, here's what to look for:

| Sound | Description | Example |
|-------|-------------|---------|
| Card Play | Whoosh, snap, or card flip | Quick, satisfying sound |
| Card Draw | Shuffle, slide | Slightly different from play |
| Skip/Reverse | Swoosh, alert | More dramatic |
| Wild Card | Magical chime, ding | Special feeling |
| UNO Button | Bell, ding, announcement | Exciting! |
| Win Sound | Fanfare, celebration | 2-3 seconds |
| Lose Sound | Sad trombone, game over | 1-2 seconds |
| Button Click | Soft click, beep | Subtle |

### Step 5: Test Audio
- Press Play in Unity
- Play a card → hear card sound
- Draw a card → hear draw sound
- Play Skip/Reverse → hear special sound
- Click UNO button → hear UNO sound
- Win/lose the game → hear win/lose sound

**If no sound:**
- Check that AudioListener exists in scene (should be on Main Camera)
- Check volume sliders in Options menu
- Check Console for errors
- Make sure audio clips are assigned in AudioManager Inspector

---

## ⚙️ PART 3: DIFFICULTY OPTIONS (3 points)

### Step 1: Add Difficulty to Options Menu
1. Open your **Game** scene
2. Find your **OptionsPanel** in Hierarchy

3. **Add Difficulty Dropdown:**
   - Right-click OptionsPanel → `UI → Dropdown - TextMeshPro`
   - Rename it to **"DifficultyDropdown"**
   - Position it in your options menu

4. **Configure the dropdown:**
   - Select DifficultyDropdown
   - In Inspector, find **TMP_Dropdown** component
   - Expand **Options** → Set these 3 options:
     - Option 0: "Easy"
     - Option 1: "Normal"
     - Option 2: "Hard"
   - Set **Value** to 1 (Normal is default)

5. **Add a label:**
   - Right-click OptionsPanel → `UI → Text - TextMeshPro`
   - Position above dropdown
   - Text: "Difficulty"

### Step 2: Setup DifficultyManager
1. In **Game** or **Menu** scene:
   - Right-click Hierarchy → `Create Empty`
   - Rename to **"DifficultyManager"**

2. Add the script:
   - Select DifficultyManager
   - Inspector → `Add Component` → "DifficultyManager"

3. **Link the dropdown:**
   - With DifficultyManager selected
   - Drag **DifficultyDropdown** from Hierarchy into the **Difficulty Dropdown** field in Inspector

### Step 3: How It Works
- **Easy:** AI thinks for 2 seconds (slow)
- **Normal:** AI thinks for 1 second
- **Hard:** AI thinks for 0.5 seconds (fast)

The difficulty automatically applies to the AI turn speed!

### Step 4: Test
- Press Play
- Open Options menu
- Change difficulty dropdown
- Play against AI - notice the speed difference

---

## 📐 PART 4: UI LAYOUT GROUPS (4 points)

This makes your card hand automatically organize cards nicely!

### Step 1: Find Your Card Hand Container
1. In **Game** scene Hierarchy
2. Find the GameObject that holds player cards
   - Look for something like "PlayerHand" or "HandContainer"
   - It should be the parent of all your card UI elements

### Step 2: Add Horizontal Layout Group
1. Select your hand container GameObject
2. Inspector → `Add Component` → Search "Horizontal Layout Group"

3. **Configure the layout:**
   In the **Horizontal Layout Group** component:
   - **Child Force Expand:**
     - Width: ❌ Unchecked
     - Height: ❌ Unchecked
   - **Child Control Size:**
     - Width: ❌ Unchecked
     - Height: ❌ Unchecked
   - **Spacing:** 10 (space between cards)
   - **Child Alignment:** Middle Center

### Step 3: Add Content Size Fitter (Optional)
To make the container grow with cards:
1. With hand container selected
2. Inspector → `Add Component` → "Content Size Fitter"
3. Set:
   - **Horizontal Fit:** Preferred Size
   - **Vertical Fit:** Preferred Size

### Step 4: Adjust in PlayerHandUI.cs (if needed)
The layout group will auto-position cards now. You might need to disable manual positioning in `PlayerHandUI.cs`:

**Optional:** If cards overlap or don't appear:
1. Open `PlayerHandUI.cs`
2. In the `UpdateHandDisplay()` method, find where it sets `rt.anchoredPosition`
3. Comment out that line (the Layout Group handles positioning now)

### Step 5: Test
- Press Play
- Cards should automatically space themselves evenly
- As you draw cards, they automatically reposition
- As you play cards, remaining cards adjust

---

## 🎯 PART 5: ADD DIFFICULTY TO MAIN MENU (Optional)

### Step 1: Add to Main Menu Scene
1. Open your **Menu** scene
2. Find the main menu panel/canvas

3. Add difficulty selector to menu:
   - Right-click → `UI → Dropdown - TextMeshPro`
   - Rename: "DifficultyDropdown"
   - Set options: Easy, Normal, Hard
   - Position it on your menu

4. Create DifficultyManager in Menu scene:
   - Right-click Hierarchy → Create Empty → "DifficultyManager"
   - Add DifficultyManager script
   - Link the dropdown

Now players can choose difficulty before starting!

---

## ✅ TESTING CHECKLIST

### Custom Cursor:
- [ ] Cursor image appears instead of default
- [ ] Click point is correct (clicks where you expect)
- [ ] Cursor persists across scenes

### Audio:
- [ ] Card play makes sound
- [ ] Drawing card makes sound
- [ ] Skip/Reverse makes special sound
- [ ] Wild cards make special sound
- [ ] UNO button makes sound
- [ ] Win game → win sound plays
- [ ] Lose game → lose sound plays
- [ ] Volume sliders control loudness

### Difficulty:
- [ ] Dropdown shows Easy/Normal/Hard
- [ ] Easy: AI is slow (2 sec)
- [ ] Normal: AI is medium (1 sec)
- [ ] Hard: AI is fast (0.5 sec)
- [ ] Setting persists after restart

### Layout Groups:
- [ ] Cards space evenly
- [ ] Cards reposition when drawn/played
- [ ] No overlapping
- [ ] Looks clean and organized

---

## 🐛 TROUBLESHOOTING

### "Cursor not showing"
- Check that cursor image Texture Type = Cursor
- Check that CustomCursor GameObject exists
- Check that cursor texture is assigned in Inspector
- Check Console for errors

### "No audio playing"
- Check AudioListener exists (Main Camera should have it)
- Check audio clips are assigned in AudioManager
- Check volume sliders aren't at 0
- Check audio files imported correctly (not corrupted)

### "Difficulty not changing AI speed"
- Check DifficultyManager exists and has script
- Check dropdown is assigned
- Play game and watch Console - should log difficulty changes

### "Layout Group messed up cards"
- Remove manual positioning in PlayerHandUI.cs
- Adjust Layout Group spacing
- Check that cards have proper RectTransform size
- Try disabling "Child Control Size" options

---

## 📊 POINTS BREAKDOWN

After completing all these:

### Requirements (10/10):
- ✅ Start menu (2 pts)
- ✅ Dynamic audio (3 pts) ← **JUST ADDED**
- ✅ Player input (5 pts)

### Bounties (~42/50):
- ✅ AI opponent (2 pts)
- ✅ AI for card game (4 pts)
- ✅ UI customization (2 pts)
- ✅ Custom cursor (1 pt) ← **JUST ADDED**
- ✅ Timer (2 pts)
- ✅ Options menu (7 pts total)
- ✅ Audio sliders (2 pts)
- ✅ Pause game (2 pts)
- ✅ Tutorial (4 pts)
- ✅ Achievements (5 pts)
- ✅ Difficulty options (3 pts) ← **JUST ADDED**
- ✅ UI Layout Groups (4 pts) ← **JUST ADDED**

**Add Quality Assurance (ask friend to test) = +3 pts**

**TOTAL: 55/60 base points + subjective 40 = 95+ potential!**

---

## 🎮 NEXT STEPS

1. Follow this guide to set everything up
2. Test thoroughly
3. Ask a friend/classmate to playtest (Quality Assurance = 3 pts)
4. Record gameplay video for submission
5. Fill out the final writeup document

Good luck! 🎉
