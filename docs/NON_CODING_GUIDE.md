# How to Do the Non-Coding Parts

Due **28 Dec 2026**. The spec requires a Blackboard zip containing (1) the Visual Studio project, (2) a standalone playable, (3) a 5-page PDF report and (4) a 1-minute demo video. You must also use **Agile** and show you can **self-learn**, backed by a reference list.

---

## 1. Agile methodology (do this first: it shapes everything else)

Scrum-style sprints fit a group project well. Record what your group **actually** does: the report should describe your real process, and markers can compare it with your commit history.

**Setup (30 min)**
1. Create a private GitHub repo and push this folder (`git init`, `git add .`, `git commit`, `git push`). The included `.gitignore` keeps out `bin/obj/dist`. Every member commits under their own name, which gives the report evidence of the iterations.
2. Create a board: **GitHub Projects** (same place as the code), Trello or Jira. Columns: *Backlog → Sprint → In progress → Review → Done*.
3. Write the **product backlog** as user stories. The `[SPEC-Rn]` list in [SPEC_MAPPING.md](SPEC_MAPPING.md) is a ready-made backlog, for example:
   * *As a player I want to click to propel my orb so that I can chase smaller orbs* (R12, R13). Acceptance: the ejecta flies towards the cursor and the player moves the opposite way.
   * Add non-functional stories too: standalone exe, pause menu, report, video.

**Suggested sprints (1 week each)**

| Sprint | Dates | Goal |
|---|---|---|
| 1 | 2–8 Dec | Everyone builds and runs the solution and reads the code. Split ownership (engine / UI / tests / docs). Play-test, then decide what to change or extend (balance, visuals, extra features) |
| 2 | 9–15 Dec | Your own changes and improvements. Write extra test cases. Render the UML diagrams. Report draft v1 |
| 3 | 16–22 Dec | Test on an ERB1004 PC. Bug fixes. Record the demo video. Report draft v2 |
| 4 | 23–28 Dec | Freeze the code, proofread the report, build the zip, submit **a day early** |

**Ceremonies:** a short stand-up 2–3 times a week (Discord/WhatsApp is fine: *done / next / blocked*). Sprint planning and review/retrospective each weekend. Screenshot the board at the end of every sprint and keep a burndown chart (GitHub Projects "Insights" or a spreadsheet). These become figures in the report.

---

## 2. The 5-page report (PDF)

Write it in Word or Google Docs (export → PDF), or LaTeX on Overleaf. **The spec forbids pasting source code**: use diagrams, tables and prose.

| Section | ~Pages | What to include |
|---|---|---|
| 1. Introduction | 0.25 | The game, the scope (what the spec requires, what was deliberately left out: R15) |
| 2. System structure: **class design** | 1.25 | Class diagram (`docs/uml/class-diagram.puml`). The three-layer split: Core model / WPF view model / view |
| 3. **Class reuse** | 0.5 | `Accretion.Core` has no WPF dependency and is reused unchanged by the UI, the unit tests and the balance-testing bot. The `Orb` hierarchy and the Strategy interfaces let new physics rules be added without editing `GameWorld` |
| 4. **Software patterns** | 1 | The pattern table in [SPEC_MAPPING.md](SPEC_MAPPING.md#design-patterns-used). For the 3–4 most important (State, Strategy, Observer, MVVM), add one sentence each on *why*, plus the state diagram and one sequence diagram |
| 5. Physics model | 0.5 | The formulae (gravity, circular orbit, momentum on absorption and ejection) and the fixed 240 Hz timestep with semi-implicit Euler |
| 6. **Testing plan** | 0.75 | See below |
| 7. Agile process | 0.25 | Sprints, board screenshots, burndown chart |
| 8. **Difficulties overcome** | 0.5 | See below |
| References | (extra) | See section 4 |

**Testing plan: what to describe**
* **Unit tests** (automated, xUnit, `dotnet test` or Visual Studio *Test Explorer*): 35 tests grouped by spec rule. Examples: mass and momentum conserved in absorption and ejection, the sun never moves, an orbit stays within 0.5% of its radius for a full period, the boundary absorbs, win/lose transitions, paused games ignore input, and generated stages never overlap and contain enough mass to win. Present them as a table: *test → requirement → expected result → pass*.
* **Simulation / balance testing**: a scripted bot played 20 seeded games per difficulty. It showed that thrust was too expensive and that retrograde orbits wiped out the food. This led to retuning (1% mass per click at 550 units/s, fewer retrograde orbs).
* **Manual acceptance tests**: a checklist your group runs before each sprint review. For example: zoom limits, pause on focus loss, resizing the window, restart from every screen, winning and losing on each difficulty, running the standalone exe on a PC without the .NET SDK (ERB1004).
* Optional: code coverage (`dotnet test --collect:"XPlat Code Coverage"`; the coverlet package is already referenced).

**Difficulties you can genuinely discuss** (only include the ones your group actually worked through or understood):
* Keeping orbits stable: explicit Euler drifts outwards. The fix was semi-implicit Euler plus a fixed timestep decoupled from the frame rate ("Fix Your Timestep").
* Gradual absorption that conserves area: deriving `r' = (d − √(2S − d²)) / 2`.
* WPF rendering performance: shared frozen brushes, one `RenderTransform` for the camera instead of recomputing screen positions.
* Keeping the model testable: no WPF types in the engine (custom `Vec2`), and events instead of direct UI calls.
* Game balance found through automated simulation (see above).
* Deployment to lab PCs: a self-contained single-file publish.

**UML diagrams ("proper modelling language", 5%)**
The `.puml` files in `docs/uml/` are UML in PlantUML text form. To get images:
* Paste a file into **https://www.plantuml.com/plantuml** → download PNG/SVG, or
* VS Code extension **"PlantUML"** (jebbs) → *Export Current Diagram*, or
* Visual Studio: install the *Class Designer* component (Visual Studio Installer → Individual components). Then right-click the project → *View → View Class Diagram* for an auto-generated class diagram.

Update the diagrams if you change the code. Keep the class diagram readable: split it per package if a page is too small.

---

## 3. Standalone playable

```powershell
.\build-release.ps1
```
This runs the tests and creates `dist\Accretion\Accretion.exe`, a single self-contained exe (about 65 MB) that needs no .NET installation.

**Test on an ERB1004 PC** before the deadline:
* Copy `dist\Accretion` to a USB stick and run it. Windows SmartScreen may warn about an unsigned exe: *More info → Run anyway*.
* Also check that the lab's Visual Studio opens `Accretion.sln`. The projects target **.NET 10** (needs Visual Studio 2026). If the lab only has VS 2022, change `net10.0` → `net8.0` (and `net10.0-windows` → `net8.0-windows`) in the three `.csproj` files and rebuild. The code uses nothing .NET 10-specific.

---

## 4. References (5%)

Use a consistent style (IEEE or APA), with an access date for web pages. Only list sources your group actually used. Starting points that match what is in the code:

1. Microsoft, "Data binding overview (WPF .NET)," Microsoft Learn. https://learn.microsoft.com/dotnet/desktop/wpf/data/
2. Microsoft, "How to: Render on a per frame interval using CompositionTarget," Microsoft Learn. https://learn.microsoft.com/dotnet/desktop/wpf/graphics-multimedia/how-to-render-on-a-per-frame-interval-using-compositiontarget
3. Microsoft, "Commanding overview (WPF)," Microsoft Learn. https://learn.microsoft.com/dotnet/desktop/wpf/advanced/commanding-overview
4. Microsoft, "The Model-View-ViewModel pattern," Microsoft Learn. https://learn.microsoft.com/dotnet/architecture/maui/mvvm
5. Microsoft, "Create a single file for application deployment," Microsoft Learn. https://learn.microsoft.com/dotnet/core/deploying/single-file/overview
6. E. Gamma, R. Helm, R. Johnson, J. Vlissides, *Design Patterns: Elements of Reusable Object-Oriented Software*, Addison-Wesley, 1994.
7. Refactoring.Guru, "Design Patterns" (State, Strategy, Observer, Template Method, Factory, Builder). https://refactoring.guru/design-patterns
8. R. Nystrom, *Game Programming Patterns*, "Game Loop" chapter. https://gameprogrammingpatterns.com/game-loop.html
9. G. Fiedler, "Fix Your Timestep!," Gaffer On Games, 2004. https://gafferongames.com/post/fix_your_timestep/
10. Wikipedia: "Momentum (Conservation)", "Centripetal force", "Circular motion", "Newton's law of universal gravitation", "Newton's laws of motion" (the links given in the spec), and "Semi-implicit Euler method".
11. xUnit.net documentation. https://xunit.net/
12. PlantUML language reference. https://plantuml.com/

If AI tools were used, check the course's academic-honesty policy and declare that use as the policy requires (usually in the references or an acknowledgement).

---

## 5. One-minute demo video ("winning moments")

1. Start the game, choose **Easy** (fastest to win), and practise a few rounds first.
2. Record with **Xbox Game Bar** (`Win + Alt + R` to start/stop; files go to *Videos\Captures*) or **OBS Studio** (*Window Capture* → "Accretion").
3. Show, in about 60 seconds: menu → click-propulsion (recoil visible) → mouse-wheel zoom → absorbing purple orbs (progress bar rising) → avoiding a red orb / the sun → crossing the target size → **"Critical Mass!"** win screen. A losing clip is optional.
4. Trim to 60 s and add captions naming each feature with **Microsoft Clipchamp** (preinstalled), then export as 1080p MP4. Name it `Demo.mp4`.

---

## 6. Building the submission zip

1. Put `Report.pdf` and `Demo.mp4` in the project root.
2. Run:
   ```powershell
   .\build-release.ps1 -Zip -GroupName "G01"
   ```
   This produces `dist\G01.zip` containing:
   * `VisualStudioProject\`: the full solution without `bin/obj`
   * `StandalonePlayable\Accretion.exe`
   * `Report.pdf`, `Demo.mp4`
3. Unzip it in a fresh folder and check that the exe runs, the `.sln` opens, the PDF opens and the video plays. Then upload to Blackboard and download it back once to confirm the upload.
