# PopMatch

A mobile match-2 puzzle game built in Unity, in the style of Toon Blast and similar casual blast puzzlers. Tap groups of same-colored blocks to pop them, reach the score target before running out of moves.

This project was submitted as the final assignment for the Mobile Game Development course. The midterm submission was a different game concept. For this final submission, I replaced that concept entirely with this match-2 game. The reason for this change is explained at the end of this document.

---

## How to Play

- The board is filled with colored blocks.
- Tap a group of 2 or more adjacent blocks of the same color to pop them.
- Each pop gives 10 points per block destroyed.
- Each level has a score target and a move limit.
- Reach the target before running out of moves to win the level.
- The game has 4 levels with increasing difficulty. After level 4 the game loops back to level 1.

---

## Assignment Requirements Checklist

- **Main menu with Play button and scene transition:** Yes. MainMenuScene → GameScene via Play button. Quit button closes the app.
- **Menu / settings / game / pause panel:** Yes. Main menu, pause panel (accessible from in-game Pause button or Escape/Back), win panel, lose panel.
- **Canvas Scaler set to Scale with Screen Size, 1080x1920 reference, correct anchors, Safe Area:** Yes. Safe area implemented for notched devices.
- **At least 3 DOTween animations, one Sequence with 3+ steps, one with OnComplete:** Yes see DOTween list below. Many more than three.
- **At least one juice effect:** Yes. Multiple juice effects: punch scale on valid taps, screen shake on large matches, score punch on score increase, panel fade on transitions.

---

## DOTween Animations Used

| File | Object | Animation | Trigger |

| Block.cs | Block transform | DOScale (OutBack) | Block spawn |
| Block.cs | Block transform | DOLocalMove (InQuad) | Gravity / fall |
| Block.cs | Block transform | DOPunchScale | Valid tap |
| Block.cs | Block transform | DOShakePosition | Invalid tap |
| BoardManager.cs | Main camera | DOShakePosition | 6+ block match |
| GameManager.cs | Win/Lose panel | Sequence (DOScale + DOFade) | Game end |
| GameManager.cs | Score text | DOPunchScale | Score increase |
| GameManager.cs | Next/Restart button | DOPunchScale | Button click |
| GameManager.cs | (timing) | DOVirtual.DelayedCall | Scene transition delay |
| MainMenu.cs | Title RectTransform | 3-step Sequence (DOScale) | Scene start |
| MainMenu.cs | Buttons CanvasGroup | DOFade (OutQuad) | Scene start |
| MainMenu.cs | Play/Quit button | DOPunchScale + fade | Button click |
| PauseManager.cs | Panel CanvasGroup | DOFade (unscaled) | Pause open/close |
| PauseManager.cs | Panel content RT | DOScale overshoot + settle | Pause open |

---

## What Changed and Why

- Match-2 click-to-pop mechanic with flood fill detection for adjacent same-colored groups.
- Gravity and refill system for the board (blocks fall down to fill empty spaces, new blocks spawn from above).
- Score system with target per level and move counter.
- Win/Lose panels with restart and next-level flows.
- Pause system with proper Time.timeScale handling and unscaled DOTween animations.
- Camera shake on large matches as a juice reward.

**Why I changed games:**
Honest answer; I ran out of time to build MindSprout(The game I submitted for my midterm) properly. The match-2 game I am submitting meets every must-have on the assignment list (main menu, scene transitions, pause system, Canvas Scaler with safe area, multiple DOTween animations including sequences and OnComplete, multiple juice effects).

---

## AI Usage

I used AI tools throughout development. Here is roughly how:

- **Claude** was used for planning out the development process.
- **Cursor** was used to actually build the game by following the plan. 

---

## How to Run

1. Open the project in Unity 6.
2. Open MainMenuScene from Assets/Scenes.
3. Press Play in the Editor, or build for Android via File → Build Settings.

---

## Known Limitations

- I do not own an Android device, so the APK build was not tested on a physical phone. The game runs correctly in Unity Editor with the Game view set to 1080x1920 portrait. According to the assignment instructions, simulator builds are accepted when device testing is not possible.
- The level loop after level 4 is intentional, there is no "you finished the game" ending screen.
- The game does not save progress between sessions.

---

## Built With

- Unity 6
- DOTween (HOTween v2) for all animations and tweening