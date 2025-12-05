# 🎯 QUICK REFERENCE: Turn Indicator Setup
**Time: 20 minutes | Solves: "Whose turn is it?" confusion**

---

## What You're Creating

A visual indicator that shows:
- 🟢 **GREEN** = "YOUR TURN" (player's turn)
- 🔴 **RED** = "AI'S TURN" (AI's turn)
- Instructions on what to do

---

## Unity Steps (15 minutes)

### 1. Create the Panel (2 min)
```
Canvas (existing)
└── TurnIndicatorPanel (new GameObject)
    ├── TurnBackground (Image)
    ├── TurnText (TextMeshPro)
    └── InstructionText (TextMeshPro)
```

### 2. Setup TurnIndicatorPanel
- Position: Top-Center, Y=-80, Width=600, Height=120
- Add Component: **TurnIndicatorUI script**

### 3. Create TurnBackground
- UI → Image
- Anchor: Stretch/Stretch
- Color: White

### 4. Create TurnText
- UI → Text - TextMeshPro
- Position: Y=-20, Width=560, Height=40
- Size: **32, Bold, White, Center**

### 5. Create InstructionText
- UI → Text - TextMeshPro
- Position: Y=15, Width=560, Height=50
- Size: **20, White, Center, Word Wrap ON**

### 6. Link Everything
Select TurnIndicatorPanel, drag:
- TurnIndicatorPanel → "Turn Indicator Panel"
- TurnText → "Turn Text"
- InstructionText → "Instruction Text"
- TurnBackground → "Turn Background"

---

## Code Steps (5 minutes)

Add to **GameController.cs**:

### In Start() method:
```csharp
// After dealing cards
if (TurnIndicatorUI.Instance != null)
{
    TurnIndicatorUI.Instance.ShowGameStart();
}
```

### In GameLoop() - Player Turn:
```csharp
// At start of player turn
if (TurnIndicatorUI.Instance != null)
{
    TurnIndicatorUI.Instance.ShowPlayerTurn();
}
```

### In GameLoop() - AI Turn:
```csharp
// At start of AI turn
if (TurnIndicatorUI.Instance != null)
{
    TurnIndicatorUI.Instance.ShowAITurn();
}
```

---

## Test It!

Press Play and check:
- ✅ "GAME START" appears
- ✅ **GREEN** "YOUR TURN" shows during player turn
- ✅ **RED** "AI'S TURN" shows during AI turn
- ✅ Colors transition smoothly

---

## Troubleshooting

**Nothing appears?**
- Check TurnIndicatorPanel is active (checkbox in Inspector)
- Verify all references are linked

**No color change?**
- Make sure TurnBackground (Image) is linked
- Check it's set to White color

**Text cut off?**
- Increase Width to 600
- Enable Word Wrapping on InstructionText

---

## Done! 🎉

Players now clearly see whose turn it is. No more confusion!

**For full details:** See VISUAL_UI_SETUP_GUIDE.md  
**For complete checklist:** See IMPLEMENTATION_CHECKLIST.md
