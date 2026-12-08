# Specification → Source Code Mapping

Every requirement in *Project Specification.pdf* is tagged in the source with a `[SPEC-Rn]` comment.
Search the solution for a tag (Visual Studio: **Ctrl+Shift+F** → `SPEC-R7`) to jump to every place that implements it.
Links below are relative to the repository root.

## Functional requirements (spec pages 2–3)

| ID | Requirement (from the spec) | Where it is implemented | How |
|----|-----------------------------|-------------------------|-----|
| R1 | C# WPF game built with Visual Studio | [Accretion.sln](../Accretion.sln), [src/Accretion.Wpf](../src/Accretion.Wpf) | WPF app (`UseWPF`) plus a separate engine library and a unit test project |
| R2 | Three orb types: player, sun, enemies | [Orb.cs:20](../src/Accretion.Core/Orbs/Orb.cs#L20), [PlayerOrb.cs:6](../src/Accretion.Core/Orbs/PlayerOrb.cs#L6), [SunOrb.cs:9](../src/Accretion.Core/Orbs/SunOrb.cs#L9), [EnemyOrb.cs:9](../src/Accretion.Core/Orbs/EnemyOrb.cs#L9) | Abstract base class with three subclasses |
| R3 | When two orbs collide the larger absorbs the smaller and grows | [AreaConservingAbsorption.cs:23](../src/Accretion.Core/Physics/AreaConservingAbsorption.cs#L23), called from [GameWorld.cs:96](../src/Accretion.Core/GameWorld.cs#L96) | Each step, mass moves from the smaller orb to the larger until they only touch. Total area is conserved: `r' = (d − √(2(R²+r²) − d²)) / 2` |
| R4 | Conservation of momentum: the orb slows down after absorbing | [Orb.cs:91-101](../src/Accretion.Core/Orbs/Orb.cs#L91) (`Absorb`) | `v' = (m·v + dm·u) / (m + dm)` |
| R5 | The sun stays static however much it absorbs | [SunOrb.cs:19](../src/Accretion.Core/Orbs/SunOrb.cs#L19) overrides the `IsStatic` hook used in [Orb.cs:99](../src/Accretion.Core/Orbs/Orb.cs#L99) and [Orb.cs:113](../src/Accretion.Core/Orbs/Orb.cs#L113) | Template Method hook: a static orb grows but its velocity and position never change |
| R6 | Smaller enemies are purple, larger ones are red | Rule: [ThreatEvaluator.cs:16](../src/Accretion.Core/Orbs/ThreatEvaluator.cs#L16). Colours: [OrbPalette.cs:17-21](../src/Accretion.Wpf/Rendering/OrbPalette.cs#L17), applied in [WorldRenderer.cs:61](../src/Accretion.Wpf/Rendering/WorldRenderer.cs#L61) | Re-evaluated every frame, so colours change as the player grows or shrinks |
| R7 | Win when the player is larger than the stage threshold | Threshold: [StageDefinition.cs:36](../src/Accretion.Core/Stages/StageDefinition.cs#L36). Check: [GameSession.cs:100-104](../src/Accretion.Core/Game/GameSession.cs#L100). State: [FinishedStates.cs:4](../src/Accretion.Core/Game/States/FinishedStates.cs#L4) | Checked after every physics step; switches to `WonState` |
| R8 | Lose when the player is completely absorbed | [GameSession.cs:95-98](../src/Accretion.Core/Game/GameSession.cs#L95), [FinishedStates.cs:16](../src/Accretion.Core/Game/States/FinishedStates.cs#L16) | Player radius below `Orb.MinimumRadius` → `Destroy()` → `LostState` |
| R9 | The sun's gravity attracts all orbs; players and enemies do not attract each other | [SunGravityField.cs:32-46](../src/Accretion.Core/Physics/SunGravityField.cs#L32), registered once in [WorldBuilder.cs:22-25](../src/Accretion.Core/Stages/WorldBuilder.cs#L22), applied in [GameWorld.cs:87-94](../src/Accretion.Core/GameWorld.cs#L87), integrated in [Orb.cs:111](../src/Accretion.Core/Orbs/Orb.cs#L111) | `a = GM/d²` towards the sun (Newton's law + 2nd law). Only one force field exists. Semi-implicit Euler at 240 Hz |
| R10 | Circular universe; orbs touching the boundary are absorbed | [AbsorbingCircularBoundary.cs:27-40](../src/Accretion.Core/Physics/AbsorbingCircularBoundary.cs#L27), called at [GameWorld.cs:105](../src/Accretion.Core/GameWorld.cs#L105), drawn at [WorldRenderer.cs:37](../src/Accretion.Wpf/Rendering/WorldRenderer.cs#L37) | The part of an orb outside the circle is removed. An orb pushed against the edge shrinks away |
| R11 | Zoom in and out with the mouse wheel | [MainWindow.xaml.cs:82-88](../src/Accretion.Wpf/MainWindow.xaml.cs#L82) → [Camera.cs:40](../src/Accretion.Wpf/Rendering/Camera.cs#L40) | Zoom is clamped. Fully zoomed out shows the whole universe |
| R12 | Left click splits off part of the player, fired towards the cursor; it becomes an enemy | [MainWindow.xaml.cs:74-80](../src/Accretion.Wpf/MainWindow.xaml.cs#L74) → [MainViewModel.cs:124](../src/Accretion.Wpf/ViewModels/MainViewModel.cs#L124) → [GameSession.cs:79](../src/Accretion.Core/Game/GameSession.cs#L79) → [EjectionSystem.cs:46](../src/Accretion.Core/Physics/EjectionSystem.cs#L46) | 1% of the player's mass leaves at 550 units/s relative speed as an `EnemyOrb(isEjecta: true)` |
| R13 | Momentum: the player recoils away from the cursor | [EjectionSystem.cs:67-71](../src/Accretion.Core/Physics/EjectionSystem.cs#L67) | `v' = (m·v − mₑ·vₑ) / (m − mₑ)` |
| R14 | Player and enemies start on stable circular orbits | [OrbitalMechanics.cs:6](../src/Accretion.Core/Physics/OrbitalMechanics.cs#L6), [OrbFactory.cs:11](../src/Accretion.Core/Stages/OrbFactory.cs#L11), [WorldBuilder.cs:29](../src/Accretion.Core/Stages/WorldBuilder.cs#L29) | Centripetal = gravitational force → `v = √(GM/r)`, perpendicular to the radius |
| R15 | *Not required:* particles, music, orbit prediction, time warp | — | Deliberately left out, as the spec allows |

## Non-functional / grading items (spec page 1)

| Grading item | Where |
|---|---|
| Fulfilling requirements (5%) | The table above, plus the unit tests in [tests/Accretion.Tests](../tests/Accretion.Tests). Each test class names the `[SPEC-Rn]` it covers |
| Design goodness: reuse and patterns (10%) | Pattern table below. The engine (`Accretion.Core`) has **no WPF dependency** and is reused unchanged by the UI, the unit tests and a balancing bot |
| Releasable: user-friendliness and robustness (5%) | Menu with difficulty choice and a how-to-play box, HUD with a progress bar and colour legend, pause/resume, restart, win/lose screens, auto-pause when the window loses focus ([MainWindow.xaml](../src/Accretion.Wpf/MainWindow.xaml), [MainViewModel.cs](../src/Accretion.Wpf/ViewModels/MainViewModel.cs)). Global crash handler with a log file ([App.xaml.cs:19](../src/Accretion.Wpf/App.xaml.cs#L19)). Fixed timestep with a frame-time cap so lag cannot break physics ([PlayingState.cs](../src/Accretion.Core/Game/States/PlayingState.cs)). The generated layout keeps the opening fair ([WorldBuilder.cs:82](../src/Accretion.Core/Stages/WorldBuilder.cs#L82)) |
| Runs on the ERB1004 machines | Self-contained single-file publish ([Accretion.Wpf.csproj](../src/Accretion.Wpf/Accretion.Wpf.csproj), [build-release.ps1](../build-release.ps1)). No .NET install needed |
| Modelling language (5%) | UML sources in [docs/uml](uml) (class, sequence and state diagrams) |

## Design patterns used

| Pattern | Classes | Purpose |
|---|---|---|
| **MVVM** | `MainWindow` (View), `MainViewModel` (ViewModel), `Accretion.Core` (Model) | UI logic is separate from rendering and from game rules |
| **State** | `IGameState`, `PlayingState`, `PausedState`, `WonState`, `LostState`, context `GameSession` | Pause, eject and time-advance behave differently per state without `if/switch` chains |
| **Strategy** | `IForceField`/`SunGravityField`, `ICollisionResolver`/`AreaConservingAbsorption`, `IBoundary`/`AbsorbingCircularBoundary` | Physics rules can be swapped. For example, a bouncing boundary or a second sun means a new class with no change to `GameWorld` |
| **Template Method** | `Orb.Absorb`, `Orb.Integrate` with the `IsStatic` hook overridden by `SunOrb` | One algorithm, with the sun's "never moves" rule plugged in |
| **Observer** | `GameWorld.OrbAdded/OrbRemoved` → `WorldRenderer`; `GameSession.StatusChanged` → `MainViewModel`; `INotifyPropertyChanged` → WPF bindings | The model never references the view |
| **Factory** | `StageFactory` (difficulty presets), `OrbFactory` (orbs on circular orbits) | Object creation lives in one place |
| **Builder** | `WorldBuilder.Build(stage)` | Builds a complete world step by step from data |
| **Command** | `RelayCommand` bound to every menu button | Buttons call ViewModel logic without code-behind |
| **Singleton / Flyweight** | Stateless state instances (`PlayingState.Instance`, …); shared frozen brushes in `OrbPalette` | Shared immutable objects |
| **Game Loop** (game-programming pattern) | `GameLoop` (WPF `CompositionTarget.Rendering`) + fixed-timestep accumulator in `PlayingState` | Smooth rendering with deterministic physics |
