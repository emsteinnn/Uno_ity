# UNO Game - New Features Setup Guide

## Features Added (20+ Bounty Points!)

### ✅ 1. Options Menu (7 points)
- Resolution selection dropdown
- Fullscreen toggle
- VSync toggle

### ✅ 2. Audio Sliders (2 points)
- Master volume
- Music volume  
- SFX volume

### ✅ 3. Pause Menu (2 points)
- Press ESC to pause/resume
- Resume, Options, Quit buttons

### ✅ 4. Tutorial System (4 points)
- 6-page tutorial on first launch
- Explains all game rules and controls
- Skip or navigate through pages

### ✅ 5. Achievement System (5 points)
- 7 achievements to unlock:
  - **First Victory** - Win your first game
  - **Speed Demon** - Win in under 60 seconds
  - **UNO Master** - Call UNO successfully
  - **Wild Streak** - Play 5 wild cards in one game
  - **Perfect Game** - Win without drawing cards
  - **Comeback King** - Win after having 10+ cards
  - **Champion** - Win 10 games total
- Popup notifications when unlocked
- Achievement menu with stats

---

## Unity Setup Instructions

### Part 1: Pause Menu

1. **Create Pause Panel:**
   - In Game scene, right-click Canvas → UI → Panel
   - Rename to "PausePanel"
   - Uncheck to make inactive
   - Set background color (semi-transparent black: R=0, G=0, B=0, A=200)

2. **Add Buttons to PausePanel:**
   - Right-click PausePanel → UI → Button (3 times)
   - Rename them: "ResumeButton", "OptionsButton", "QuitButton"
   - Change their text labels
   - Position vertically in center

3. **Create PauseManager:**
   - Create Empty GameObject: "PauseManager"
   - Add PauseManager script
   - Assign: PausePanel, ResumeButton, OptionsButton, QuitButton

---

### Part 2: Options Menu

1. **Create Options Panel:**
   - Right-click Canvas → UI → Panel
   - Rename to "OptionsPanel"
   - Uncheck to make inactive

2. **Add Resolution Dropdown:**
   - Right-click OptionsPanel → UI → Dropdown - TextMeshPro
   - Rename to "ResolutionDropdown"
   - Add label above it: "Resolution"

3. **Add Toggles:**
   - Right-click OptionsPanel → UI → Toggle (2 times)
   - Rename: "FullscreenToggle", "VsyncToggle"
   - Add labels: "Fullscreen", "VSync"

4. **Add Volume Sliders:**
   - Right-click OptionsPanel → UI → Slider (3 times)
   - Rename: "MasterVolumeSlider", "MusicVolumeSlider", "SFXVolumeSlider"
   - For each slider:
     - Set Min Value: 0, Max Value: 1
     - Add a TextMeshPro label next to it (for percentage display)

5. **Add Close Button:**
   - Right-click OptionsPanel → UI → Button
   - Text: "Close"
   - Link to OptionsManager.HideOptions()

6. **Create OptionsManager:**
   - Create Empty GameObject: "OptionsManager"
   - Add OptionsManager script
   - Assign all UI elements in Inspector

---

### Part 3: Tutorial

1. **Create Tutorial Panel:**
   - Right-click Canvas → UI → Panel
   - Rename to "TutorialPanel"
   - Center it with decent size (800x500)

2. **Add Tutorial Text:**
   - Right-click TutorialPanel → UI → Text - TextMeshPro
   - Rename to "TutorialText"
   - Make it large, centered
   - Enable word wrap

3. **Add Page Indicator:**
   - Right-click TutorialPanel → UI → Text - TextMeshPro
   - Rename to "PageIndicator"
   - Position at bottom: "1 / 6"

4. **Add Buttons:**
   - Right-click TutorialPanel → UI → Button (2 times)
   - Rename: "NextButton" (text: "Next"), "SkipButton" (text: "Skip")
   - Position at bottom

5. **Create TutorialManager:**
   - Create Empty GameObject: "TutorialManager"
   - Add TutorialManager script
   - Assign: TutorialPanel, TutorialText, PageIndicator, NextButton, SkipButton

---

### Part 4: Achievements

1. **Create Achievement Notification:**
   - Right-click Canvas → UI → Panel
   - Rename to "AchievementNotificationPanel"
   - Make it small (400x100)
   - Position at top-right corner
   - Uncheck to make inactive

2. **Add Notification Content:**
   - Right-click panel → UI → Text - TextMeshPro (2 times)
   - Rename: "AchievementTitle" (bold, larger), "AchievementDescription" (smaller)
   - Optional: Add an icon Image

3. **Create Achievement Notification Manager:**
   - Create Empty GameObject: "AchievementNotification"
   - Add AchievementNotification script
   - Assign: NotificationPanel, TitleText, DescriptionText

4. **Create Achievement Menu (Optional):**
   - Right-click Canvas → UI → Panel
   - Rename to "AchievementMenuPanel"
   - Add a ScrollView for listing achievements
   - Add TextMeshPro for stats display
   - Add close button

5. **Create AchievementManager:**
   - Create Empty GameObject: "AchievementManager"
   - Add AchievementManager script
   - This persists across scenes (DontDestroyOnLoad)

---

## Testing Checklist

### Pause Menu:
- [ ] Press ESC - game pauses
- [ ] Press ESC again - game resumes
- [ ] Resume button works
- [ ] Options button opens options menu
- [ ] Quit button returns to main menu

### Options Menu:
- [ ] Resolution dropdown shows all resolutions
- [ ] Changing resolution works
- [ ] Fullscreen toggle works
- [ ] VSync toggle works
- [ ] Volume sliders move and show percentage
- [ ] Settings persist after restarting game

### Tutorial:
- [ ] Shows automatically on first launch
- [ ] Next button advances pages
- [ ] Skip button closes tutorial
- [ ] Last page says "Start Game!"
- [ ] Doesn't show on subsequent launches

### Achievements:
- [ ] Win first game - unlocks "First Victory"
- [ ] Win in under 60 seconds - unlocks "Speed Demon"
- [ ] Click UNO button - unlocks "UNO Master"
- [ ] Play 5 wild cards - unlocks "Wild Streak"
- [ ] Popup notification appears when unlocked
- [ ] Achievements persist after closing game

---

## Rubric Points Summary

### Already Had:
- ✅ AI opponent (2 pts)
- ✅ AI for card game (4 pts)
- ✅ Timer (2 pts)
- ✅ UI customization (2 pts)

### Just Added:
- ✅ Options menu (7 pts)
- ✅ Audio sliders (2 pts)
- ✅ Pause game (2 pts)
- ✅ Tutorial (4 pts)
- ✅ Achievements (5 pts)

**New Total: ~30 bounty points!**

---

## Next Steps to Add More Points

### Easy Additions (5-10 min each):
1. **Sound Effects (3 pts requirement)** - Add card play sounds
2. **Quality Assurance (3 pts)** - Have someone playtest and write feedback
3. **Custom cursor (1 pt)** - Change mouse cursor image
4. **Dialogue (1 pt)** - Add NPC dialogue or game tips

### Medium Additions (30 min):
1. **Multiple save slots (5 pts)** - Let player choose save file
2. **Difficulty options (3 pts)** - Easy/Normal/Hard AI
3. **Additional audio sliders (2 pts)** - Add more categories

---

## Important Notes

- All new scripts are in `Assets/Scripts/`
- All features use PlayerPrefs for saving
- PauseManager freezes time with `Time.timeScale = 0`
- AchievementManager persists with DontDestroyOnLoad
- Tutorial only shows once (stored in PlayerPrefs)

Good luck with your project! 🎮
