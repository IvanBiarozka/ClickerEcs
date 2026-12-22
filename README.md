# ClickerEcs

Idle tycoon game in the spirit of AdVenture Capitalist, built on **Unity 6** with an **ECS architecture** (LeoECS Lite).

<!-- TODO: gameplay GIF -->

## Features

- Buy businesses, level them up, purchase revenue improvements; income accrues every frame.
- Data-driven balance: each business is a `BusinessDataContainer` ScriptableObject.
- Persistent progress: JSON save keyed by stable business IDs, written on every purchase, on app pause and on exit.
- 50+ automated tests (EditMode: all systems, formulas, save service; PlayMode: smoke test of the real scene).

## Tech stack

| | |
|---|---|
| Engine | Unity 6 (`6000.5.0f1`), URP 2D, uGUI + TextMeshPro |
| ECS | [LeoECS Lite](https://github.com/Leopotam/ecslite) + [ecslite-di](https://github.com/Leopotam/ecslite-di) + [ecslite-unity-ugui](https://github.com/Leopotam/ecslite-unity-ugui) |
| Scene → entity conversion | [UniLeo-Lite](https://github.com/voody2506/UniLeo-Lite) |
| Tests | Unity Test Framework (NUnit) |

## Architecture

```
Button click ──► event component on the business entity
                     │
   ┌─────────────────▼───────────────────────────────────────────┐
   │ RevenueSystem → UnlockBusinessSystem → ImproveBusinessSystem │
   │ → LevelUpBusinessSystem → SaveGameSystem                     │
   └──────────────────────────────────────────────────────────────┘
                     │ SaveGameEvent
                     ▼
                SaveService (JSON, persistentDataPath)
```

- **Entities:** one bank (`BankComponent`) and N businesses (`RevenueComponent`), converted from the scene.
- **Events:** one-frame tag components (`UnlockBusinessEvent`, `LevelUpBusinessEvent`, …) raised on the business entity and removed by the system that handles them.
- **Startup:** `LoadGameSystem` restores state before `InitBusinessSystem` draws the UI.
- **Economy formulas** live in `EconomyFormulas` (pure, unit-tested).

More detail: [Docs/ProjectStructure.md](Docs/ProjectStructure.md).

## Project layout

```
Assets/_Project/
├── Data/        business configs (ScriptableObject)
├── Prefabs/  Scenes/
└── Scripts/     ClickToEarn.Runtime.asmdef
    ├── Components/ Events/ Systems/ ComponentProviders/
    ├── Economy/ Data/ Services/Save/ Views/ Infrastructure/
    ├── Editor/           ClickToEarn.Editor.asmdef (Tools → Save → Clear Save File)
    └── Tests/EditMode/   Tests/PlayMode/
```

## Getting started

1. Open the project in Unity `6000.5.0f1`. The git packages resolve automatically.
2. Open `Assets/_Project/Scenes/Main.unity` and press Play.
3. To reset progress, use **Tools → Save → Clear Save File**.

## Running tests

In the editor, use **Window → General → Test Runner**, then run EditMode and PlayMode.

From the terminal (the project must be closed in the editor):

```bash
UNITY=/Applications/Unity/Hub/Editor/6000.5.0f1/Unity.app/Contents/MacOS/Unity
$UNITY -batchmode -projectPath . -runTests -testPlatform EditMode -testResults editmode.xml
$UNITY -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults playmode.xml
```

PlayMode tests move your local save aside and restore it afterwards.

## Documentation

- [Roadmap](Docs/Roadmap.md)
- [Code style](Docs/CodeStyle.md)
- [Framework notes](Docs/README.md)
