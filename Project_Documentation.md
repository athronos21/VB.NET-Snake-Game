# Snake Game — Project Documentation

**Course Weight:** 10%  
**Language:** Visual Basic .NET (VB.NET)  
**Platform:** Windows Desktop Application (Windows Forms)  
**Compiled Output:** `snake/snake/bin/Debug/snake.exe`  
**First Created:** 26 April 2015  

---

## 1. Background Information

The Snake game is one of the most iconic and universally recognized arcade games in computing history. It was originally popularized on Nokia mobile phones in the late 1990s and has since become a staple exercise in programming education due to its clear rules, manageable complexity, and immediate visual feedback.

In this project, the classic Snake game has been reimplemented as a fully functional Windows desktop application using Visual Basic .NET and the Windows Forms framework. The game features a styled main menu, three selectable difficulty levels, three distinct game modes, real-time keyboard-driven gameplay, animated snake movement using directional image sprites, obstacle-based challenges, and a session-based high score tracking system.

The application consists of four forms:

- **Form1** — the main menu and settings screen
- **game** — the core gameplay screen
- **GameOver** — the post-game result dialog
- **About** — project information screen

The snake is represented on a 20×20 grid (300×300 pixels, each cell 15×15px), and movement is driven by a `System.Windows.Forms.Timer` that ticks at a configurable interval depending on the selected difficulty.

---

## 2. Statement of the Problem

Many beginner-to-intermediate programming students struggle to connect theoretical programming concepts — such as arrays, loops, timers, event handling, and conditional logic — to real, complete, and engaging applications. Abstract textbook exercises fail to demonstrate how these concepts work together in a cohesive system.

Additionally, while the Snake game concept is simple and well understood, most existing student implementations are either:

- **Too minimal** — no difficulty settings, no game modes, no visual polish
- **Too complex** — built on game engines like Unity or Pygame, which introduce unnecessary overhead for a VB.NET course

**The problem this project addresses:**  
There is a need for a complete, well-structured, beginner-friendly Snake game built entirely in VB.NET Windows Forms that demonstrates core programming concepts — arrays, loops, timers, event-driven input, collision detection, and multi-form navigation — in a fun, interactive, and visually polished way, without relying on any external libraries or game engines.

---

## 3. Justification for the Proposed Solution

A Windows Forms VB.NET application was chosen as the solution for the following reasons:

| Reason | Justification |
|--------|--------------|
| **Language alignment** | VB.NET is the language of the course — no new language or framework needed |
| **Windows Forms designer** | Provides visual drag-and-drop UI layout, making form design fast and intuitive |
| **Timer control** | `System.Windows.Forms.Timer` provides a clean, single-threaded game loop without threading complexity |
| **Label-as-sprite rendering** | Using `Label` controls with PNG images as game objects is a beginner-friendly rendering approach that avoids complex GDI+ drawing for most elements |
| **GDI+ for walls** | The `OnPaintBackground` override is used to draw wall blocks in Full Border mode, demonstrating custom graphics drawing |
| **Zero external dependencies** | The entire project runs on the standard .NET Framework — no NuGet packages, no third-party libraries |
| **Three difficulty levels** | Easy (350ms), Medium (250ms), Hard (150ms) — demonstrates conditional logic and timer manipulation |
| **Three game modes** | Full Border, Block, Full Open — demonstrates different collision and boundary handling strategies |
| **Progressive difficulty** | Speed increases every 5 food items eaten (interval decreases by 25ms, minimum 100ms) — demonstrates dynamic state management |
| **High score tracking** | Session-based high score using shared variables across forms — demonstrates inter-form communication |

The solution directly wraps core programming concepts inside an engaging, familiar game that is easy to understand, play, and extend.

---

## 4. List of Technologies Used

| Technology | Version / Details | Purpose |
|------------|------------------|---------|
| **Visual Basic .NET (VB.NET)** | .NET Framework | Primary programming language |
| **Windows Forms (WinForms)** | .NET Framework | GUI framework for all 4 screens |
| **.NET Framework** | 4.x | Runtime environment |
| **Visual Studio IDE** | 2013 / 2015+ | Development, form designer, compiler, debugger |
| **System.Windows.Forms.Timer** | Built-in | Game loop — drives snake movement at configurable intervals |
| **System.Drawing** | Built-in | Colors, fonts, GDI+ painting for wall blocks |
| **System.Drawing.Graphics** | Built-in | Custom wall rendering via `OnPaintBackground` override |
| **PNG Image Resources** | 8 images | Snake head (4 directions), body segments (3 variants), food sprite |
| **Label Controls** | WinForms | Used as interactive menu buttons AND as game object sprites |
| **Wine + Wine Mono** | Wine 9.0 | Used to run the compiled `.exe` on Linux for testing |

### Image Resources Used

| File | Purpose |
|------|---------|
| `up.png` | Snake head facing up |
| `down.png` | Snake head facing down |
| `left.png` | Snake head facing left |
| `right.png` | Snake head facing right |
| `food.png` | Food item sprite |
| `snake body.png` | Body segment variant 1 |
| `snake body1.png` | Body segment variant 2 |
| `snake body2.png` | Body segment variant 3 |

---

## 5. Screenshots of the Interface

> The game is compiled and running as `snake/snake/bin/Debug/snake.exe`.  
> Take screenshots directly from the running application on your desktop.

### Screen 1 — Main Menu (Form1)

**What to capture:** The full main menu window showing:
- Game title at the top
- Level selector: **Easy** (light green) / **Medium** (yellow) / **Hard** (orange-red) — selected option is underlined
- Mode selector: **Full Border** (sky blue) / **Block** (violet) / **Full Open** (aquamarine) — selected option is underlined
- High score display (gold text if score exists, gray "No high score yet" if not)
- **START** button (red, turns sky blue on hover)
- **ABOUT** button (medium purple, turns white on hover)
- **QUIT** button (wheat, turns light pink on hover)

---

### Screen 2 — Game Screen (game form) — Full Border Mode

**What to capture:** The active game showing:
- Gray wall blocks drawn around the entire perimeter (outer ring of the 20×20 grid)
- Snake with directional head image + body segments
- Food sprite visible on the grid
- Title bar showing: `Snake  |  Medium  |  Full Border  |  Score: 0`

---

### Screen 3 — Game Screen — Block Mode

**What to capture:** The active game showing:
- 30 obstacle bar labels scattered across the grid (no wall border)
- Snake navigating around the bars
- Title bar showing: `Snake  |  Medium  |  Block  |  Score: 3`

---

### Screen 4 — Game Screen — Full Open Mode

**What to capture:** The active game showing:
- Clean grid with no walls and no bars
- Snake wrapping from one edge to the opposite
- Title bar showing: `Snake  |  Easy  |  Full Open  |  Score: 7`

---

### Screen 5 — Game Over Dialog (GameOver form) — Normal

**What to capture:** The dialog showing:
- "Score: X" label
- "High Score: Y" label
- **RESTART** button (sky blue)
- **EXIT** button (orange-red)

---

### Screen 6 — Game Over Dialog — New High Score

**What to capture:** The dialog showing:
- "Score: X" label
- "High Score: X" label in **gold**
- **"New High Score!"** label visible
- Form is slightly taller (resizes dynamically)
- **RESTART** and **EXIT** buttons

---

### Screen 7 — About Screen (About form)

**What to capture:** The about dialog showing:
- Project/developer information
- **CLOSE** button (orange-red, turns white on hover)

---

## 6. Data Management (Database Operations)

### Important Note on Data Storage

This project **does not use a relational database** (no SQL, no Access, no SQLite). All game data is managed in-memory using VB.NET shared variables. This is appropriate for a single-session arcade game where persistence between sessions is not a core requirement.

### Current In-Memory Data Operations

| Operation | What Happens | Where in Code |
|-----------|-------------|---------------|
| **ADD / Initialize** | Score resets to 0, snake resets to 3 segments, new food spawns | `ResetGame()` in `game.vb` |
| **UPDATE score** | Score increments by 1 each time food is eaten | `EatFood()` in `game.vb` — `score += 1` |
| **UPDATE high score** | High score updated if current score exceeds it | `GameOver()` in `game.vb` — `If score > Form1.HighScore Then Form1.HighScore = score` |
| **READ high score** | High score displayed on main menu after each game | `UpdateScoreDisplay()` in `Form1.vb` |
| **READ score** | Score shown live in title bar during gameplay | `UpdateTitle()` in `game.vb` |
| **DELETE / Reset** | High score resets to 0 when application is closed | Application exit — no persistence |

### Code Evidence of Each Operation

**ADD — New game initialized (score = 0, snake = 3 segments):**
```vb
' game.vb — ResetGame()
snakeLen = 3
score    = 0
snakeX(0) = 12 : snakeY(0) = 10   ' head
snakeX(1) = 13 : snakeY(1) = 10
snakeX(2) = 14 : snakeY(2) = 10
```

**UPDATE — Score incremented when food is eaten:**
```vb
' game.vb — EatFood()
score += 1
If snakeLen < MAX_LEN Then
    bodyLabels(snakeLen).Visible = True
    snakeLen += 1
End If
```

**UPDATE — High score saved when beaten:**
```vb
' game.vb — GameOver()
If score > Form1.HighScore Then
    Form1.HighScore = score
End If
```

**READ — High score displayed on main menu:**
```vb
' Form1.vb — UpdateScoreDisplay()
If HighScore > 0 Then
    lblScore.Text = "High Score: " & HighScore
    lblScore.ForeColor = Color.Gold
Else
    lblScore.Text = "No high score yet"
    lblScore.ForeColor = Color.Gray
End If
```

**READ — Live score shown in title bar:**
```vb
' game.vb — UpdateTitle()
Me.Text = "Snake  |  " & lvl & "  |  " & typ & "  |  Score: " & score
```

### Proposed File-Based Persistence (Future Enhancement)

To make the high score persist between sessions, the following file operations could be added:

**Save (Write/Update):**
```vb
File.WriteAllText("highscore.txt", Form1.HighScore.ToString())
```

**Load (Read):**
```vb
If File.Exists("highscore.txt") Then
    Form1.HighScore = Integer.Parse(File.ReadAllText("highscore.txt"))
End If
```

**Reset (Delete):**
```vb
File.Delete("highscore.txt")
Form1.HighScore = 0
```

---

## 7. Application Flow

```
Application Start
       │
       ▼
  Form1 — Main Menu
       │  Select Level: Easy / Medium / Hard
       │  Select Mode:  Full Border / Block / Full Open
       │  View High Score
       │
       ├──[START]──────────────────────────────────────┐
       │                                               ▼
       │                                     game — Game Screen
       │                                          │
       │                                          │  Timer ticks every 150–350ms
       │                                          │  Snake moves, food spawns
       │                                          │  Collision detected
       │                                          │
       │                                          ▼
       │                                   GameOver Dialog
       │                                     │         │
       │                              [RESTART]       [EXIT]
       │                                 │               │
       │                                 ▼               ▼
       │                           ResetGame()      game.Close()
       │                                                  │
       └──────────────────────────────────────────────────┘
                                    Form1 shown again
       │
       ├──[ABOUT]──► About Dialog ──[CLOSE]──► Form1
       │
       └──[QUIT]───► Application.Exit()
```

---

## 8. Conclusion

The Snake Game project successfully demonstrates the practical application of core VB.NET programming concepts in a complete, functional, and visually polished desktop application. It covers:

- **Arrays** — snake body coordinates (`snakeX`, `snakeY`), bar positions (`bar_x`, `bar_y`)
- **Loops** — body shifting, collision detection, rendering, food validation
- **Timers** — event-driven game loop with dynamic interval adjustment
- **Event handling** — keyboard input, mouse hover effects, form events
- **Conditional logic** — direction validation, border handling, collision checks
- **Multi-form navigation** — Form1 ↔ game ↔ GameOver ↔ About
- **GDI+ custom drawing** — wall rendering via `OnPaintBackground` override
- **Inter-form communication** — shared variables for settings and high score

All of this is achieved with zero external dependencies, using only the standard .NET Framework and Visual Studio — making it an ideal academic project for a VB.NET course.
