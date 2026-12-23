# ClickerEcs

Idle tycoon game in the spirit of AdVenture Capitalist, built on **Unity 6** with an **ECS architecture** (LeoECS Lite).

<!-- TODO: gameplay GIF -->

## Features

- Buy businesses, level them up, purchase revenue improvements; income accrues every frame.
- Data-driven balance: each business is a `BusinessDataContainer` ScriptableObject.
- Persistent progress: JSON save keyed by stable business IDs, written on every purchase, on app pause and on exit.
- 62 automated tests (EditMode: all systems, formulas, save service, config validation, GC allocations; PlayMode: smoke test of the real scene).

## Tech stack

| | |
|---|---|
| Engine | Unity 6 (`6000.5.0f1`), URP 2D, uGUI + TextMeshPro |
| DI | [VContainer](https://github.com/hadashiA/VContainer) 1.19.0 — composition root |
| ECS | [LeoECS Lite](https://github.com/Leopotam/ecslite) + [ecslite-di](https://github.com/Leopotam/ecslite-di) + [ecslite-unity-ugui](https://github.com/Leopotam/ecslite-unity-ugui) |
| Scene → entity conversion | [UniLeo-Lite](https://github.com/voody2506/UniLeo-Lite) (embedded, patched for official ecslite) |

All git dependencies are pinned (LeoECS by commit, VContainer by tag). LeoECS Lite is no longer maintained but stable; staying on it is a deliberate choice, see [Docs/Frameworks/LeoEcsLite.md](Docs/Frameworks/LeoEcsLite.md).
| Tests | Unity Test Framework (NUnit) |

## Architecture

```
GameLifetimeScope (VContainer) ─► SaveService, ITimeService, ApplicationEvents ─► EcsGame (entry point)

Button click ─► BusinessInputSystem ─► request event on the business entity
                                              │
  Gameplay     RevenueSystem → UnlockBusinessSystem → ImproveBusinessSystem → LevelUpBusinessSystem
               (data only; raise BusinessChangedEvent / BalanceChangedEvent / SaveGameEvent)
                                              │
  Persistence  SaveGameSystem ─► SaveService (JSON, persistentDataPath)
  View         BusinessViewSystem, MoneyViewSystem (re-render on *ChangedEvent)
  Cleanup      DelHereSystem<BusinessChangedEvent>, DelHereSystem<BalanceChangedEvent>
```

- **Entities:** one bank (`BankComponent`) and N businesses (`RevenueComponent`), converted from the scene. UI links live in separate `BusinessViewComponent` / `MoneyViewComponent`, so gameplay systems never touch views and are tested without UI.
- **Events:** one-frame tag components (`UnlockBusinessEvent`, `LevelUpBusinessEvent`, …) raised on the business entity and removed by the system that handles them.
- **Startup:** `LoadGameSystem` restores state, then `InitViewsSystem` marks everything changed for the first render.
- **Time** comes from an injected `ITimeService`, so income is tested with a fixed step.
- **Composition root:** VContainer's `GameLifetimeScope` registers app services and starts `EcsGame` (a plain C# entry point that owns the world); systems receive services via ecslite-di.
- **Zero GC per frame:** the system pipeline is checked with `Is.Not.AllocatingGCMemory()`, and a development build logs per-frame allocations (`FrameAllocationMonitor`): 0 allocating frames out of ~100k.
- **Economy formulas** live in `EconomyFormulas` (pure, unit-tested).

More detail: [Docs/ProjectStructure.md](Docs/ProjectStructure.md).

## Project layout

```
Assets/_Project/
├── Data/        business configs (ScriptableObject)
├── Prefabs/  Scenes/
└── Scripts/     ClickToEarn.Runtime.asmdef
    ├── Components/ Events/ ComponentProviders/
    ├── Systems/{Input,Gameplay,Persistence,View,Common}/
    ├── Economy/ Data/ Services/Save/ Views/ Infrastructure/
    ├── Editor/           ClickToEarn.Editor.asmdef (Tools → Save → Clear Save File, Tools → Build → Development (macOS))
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
