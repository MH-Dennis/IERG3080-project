# Accretion — IERG3080 Group Project (Fall 2026)

A C# / WPF game built to the course specification: you are an orb circling a sun. When two orbs touch, the larger absorbs the smaller.
Click to fire bits of yourself and steer with the recoil. Grow past the target size to win.

## Running

* **Standalone:** run `dist\Accretion\Accretion.exe` (built by `build-release.ps1`). Nothing needs to be installed.
* **From source:** open `Accretion.sln` in Visual Studio 2026 (or any IDE with the .NET 10 SDK), set **Accretion.Wpf** as the startup project and press F5.

## Controls

| Input | Action |
|---|---|
| Left click | Fire a piece of yourself towards the cursor (you recoil the other way) |
| Mouse wheel / `+` `-` | Zoom in / out |
| `F` | Switch between follow-player camera and free camera (right-drag to pan) |
| `P` / `Esc` / `Space` | Pause / resume |
| `R` | Restart the stage |

Purple orbs are smaller than you (food). Red orbs are larger (danger). The sun pulls everything in, and the edge of the universe absorbs whatever touches it.

## Solution layout

```
Accretion.sln
├─ src/Accretion.Core     Game engine: orbs, physics, stages, game states. No WPF dependency.
├─ src/Accretion.Wpf      WPF front end: MVVM view model, camera, renderer, game loop.
├─ tests/Accretion.Tests  xUnit tests for every spec rule (35 tests).
├─ docs/SPEC_MAPPING.md   Spec requirement → source file/line, plus the design patterns used.
├─ docs/NON_CODING_GUIDE.md  How to do the report, UML, Agile, video and submission.
├─ docs/uml/*.puml        UML diagrams (PlantUML) for the report.
└─ build-release.ps1      Tests + standalone exe (+ optional submission zip).
```

## Building and testing from the command line

```powershell
dotnet test
.\build-release.ps1                       # tests + dist\Accretion\Accretion.exe
.\build-release.ps1 -Zip -GroupName G01   # also builds dist\G01.zip for Blackboard
```

## Tuning

All stage numbers (sun gravity, sizes, enemy count, win size, thrust strength) live in
`src/Accretion.Core/Stages/StageDefinition.cs`. The Easy/Normal/Hard presets are in `StageFactory.cs`.
