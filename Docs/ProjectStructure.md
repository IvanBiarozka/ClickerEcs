# Структура проекта

- **Движок:** Unity 6 (`6000.5.0f1`), URP 2D, uGUI + TextMeshPro.
- **Архитектура:** ECS на LeoECS Lite, системы получают зависимости через `ecslite-di`, сущности создаются из сцены через UniLeo-Lite.
- **Корневой namespace:** `ClickToEarn`.

## Текущее дерево

```
ClickerEcs/
├── Assets/
│   ├── _Project/                      # весь код и контент игры
│   │   ├── Data/                      # ScriptableObject-конфиги бизнесов (BusinessData1/2.asset)
│   │   ├── Prefabs/                   # Business.prefab, LayoutPair.prefab
│   │   ├── Scenes/                    # Main.unity — единственная сцена
│   │   └── Scripts/
│   │       ├── Infrastructure/        # EcsEntryPoint — composition root, жизненный цикл мира
│   │       ├── Components/            # данные ECS (struct)
│   │       ├── ComponentProviders/    # MonoProvider<T> для UniLeo (компонент на GameObject → на entity)
│   │       ├── Events/                # one-frame события-теги (struct без полей)
│   │       ├── Systems/               # вся игровая логика
│   │       ├── Data/                  # классы ScriptableObject-конфигов
│   │       ├── Economy/               # EconomyFormulas — чистые формулы баланса
│   │       ├── Attributes/            # атрибуты инспектора (ReadOnly)
│   │       ├── Views/                 # MonoBehaviour-обёртки над UI
│   │       ├── Services/Save/         # SaveService + DTO сохранения
│   │       ├── Editor/                # ClickToEarn.Editor.asmdef — editor-утилиты (SaveFileCleaner), drawers (ReadOnlyDrawer)
│   │       ├── Tests/EditMode/        # ClickToEarn.Tests.EditMode.asmdef — юнит-тесты
│   │       ├── Tests/PlayMode/        # ClickToEarn.Tests.PlayMode.asmdef — smoke-тест сцены Main
│   │       └── ClickToEarn.Runtime.asmdef   # покрывает всё в Scripts/, кроме Editor/ и Tests/
│   ├── DefaultFolders/
│   └── TextMesh Pro/                  # ресурсы TMP (не трогать)
├── Docs/                              # эта документация
├── Packages/manifest.json             # зависимости, включая git-пакеты Leopotam/UniLeo
└── ProjectSettings/
```

## Архитектура

### Сущности

| Сущность | Компоненты | Откуда берётся |
|---|---|---|
| Банк (одна) | `BankComponent`, `LastSaveTimeComponent` (после загрузки) | GameObject с `BankComponentProvider` |
| Бизнес (N штук) | `RevenueComponent` + временные события | GameObject с `RevenueComponentProvider` |

События (`UnlockBusinessEvent`, `LevelUpBusinessEvent`, `SmallImproveBusinessEvent`, `HugeImproveBusinessEvent`, `SaveGameEvent`) вешаются **на сущность бизнеса** и удаляются системой, которая их обработала.

### Порядок систем (`EcsEntryPoint.AddSystems`)

```
PreInit: WorldInitSystem (UniLeo, добавляется ConvertScene) — создаёт сущности из сцены
Init:   LoadGameSystem → InitBusinessSystem → RevenueSystem.Init
Run:    RevenueSystem → UnlockBusinessSystem → ImproveBusinessSystem → LevelUpBusinessSystem → SaveGameSystem
Destroy: InitBusinessSystem (отписка) → SaveGameSystem (финальное сохранение)
```

Порядок важен:
- `LoadGameSystem` должна идти раньше `InitBusinessSystem`, чтобы UI отрисовался уже по загруженным данным.
- `SaveGameSystem` должна идти последней, чтобы поймать `SaveGameEvent` от всех систем покупок в этом же кадре.

### Поток одного действия (пример: Level Up)

```
Button.onClick (лямбда из InitBusinessSystem)
  → _levelUpPool.Add(entity)                     // событие на сущности бизнеса
  → LevelUpBusinessSystem.Run: проверка денег, level++, обновление View, Add(SaveGameEvent), Del(LevelUpBusinessEvent)
  → SaveGameSystem.Run: снимок всех бизнесов и банка → SaveService.Save → Del(SaveGameEvent)
```

## Сборки (asmdef)

| Сборка | Папка | Ссылки | Платформы |
|---|---|---|---|
| `ClickToEarn.Runtime` | `Scripts/` | `Leopotam.EcsLite`, `Leopotam.EcsLite.Di`, `Leopotam.EcsLite.Unity.Ugui`, `Unity.TextMeshPro`, `UnityEngine.UI` | все |
| `ClickToEarn.Editor` | `Scripts/Editor/` | `ClickToEarn.Runtime` | Editor |
| `ClickToEarn.Tests.EditMode` | `Scripts/Tests/EditMode/` | Runtime + ECS + TMP/UI + TestRunner, `nunit.framework.dll` | Editor, `UNITY_INCLUDE_TESTS` |
| `ClickToEarn.Tests.PlayMode` | `Scripts/Tests/PlayMode/` | Runtime + TMP/UI + TestRunner, `nunit.framework.dll` | все, `UNITY_INCLUDE_TESTS` |

UniLeo-Lite своей сборки не имеет: через `asmref` его код компилируется **внутрь** `Leopotam.EcsLite`, поэтому отдельная ссылка не нужна.

## Тесты

- Тесты лежат в `Scripts/Tests/EditMode`, базовый класс `EcsTestBase` создаёт свежий мир и временную папку сохранений на каждый тест.
- `TestObjects` собирает `BusinessView` / `MoneyView` / `BusinessDataContainer` с заполненными сериализованными полями (через `SerializedObject`), потому что системы пока обращаются к View напрямую.
- Запуск в редакторе: **Window → General → Test Runner → EditMode → Run All**.
- Запуск из терминала (редактор с этим проектом должен быть закрыт):
  ```bash
  /Applications/Unity/Hub/Editor/6000.5.0f1/Unity.app/Contents/MacOS/Unity -batchmode \
    -projectPath . -runTests -testPlatform EditMode -testResults results.xml -logFile -
  ```
- PlayMode: то же с `-testPlatform PlayMode`. Если редактор падает в Burst-компиляторе при входе в Play Mode (наблюдалось на 6000.5.0f1), добавить флаг `-burst-disable-compilation`; наш код Burst не использует.
- PlayMode-тест запускает настоящую сцену: перед тестом он убирает локальный `save.json` в сторону, а после теста возвращает обратно.

### Сохранения

- Файл: `Application.persistentDataPath/save.json` (`JsonUtility`).
- Когда пишется: после каждой покупки, при `OnApplicationPause(true)` и в `Destroy` мира.
- Бизнесы сопоставляются по `BusinessDataContainer.Id` (поле `id` в `BusinessSaveData`). Сейвы без ID (старый формат) загружаются по порядку фильтра.
- `Id` — это **GUID ассета** из его `.meta`. `OnValidate` (только в редакторе) держит их равными: новый ассет получает ID сам, дубликат (Ctrl+D) — свой, ручная правка откатывается. В инспекторе поле только для чтения (`[ReadOnly]` + `ReadOnlyDrawer`).
- Чем это грозит: если потерять или пересоздать `.meta` конфига, GUID и ID изменятся, и прогресс этого бизнеса потеряется. Конфиги перемещать и переименовывать только в редакторе Unity или через `git mv` вместе с `.meta`.

## Целевая структура (после этапов 1–2 roadmap)

```
Assets/_Project/
├── Art/ Audio/ Prefabs/ Scenes/ Configs/
└── Scripts/
    ├── Runtime/                       # ClickToEarn.Runtime.asmdef
    │   ├── Infrastructure/            # EcsEntryPoint, LifetimeScope (VContainer)
    │   ├── Ecs/
    │   │   ├── Components/
    │   │   ├── Events/                # one-frame события
    │   │   ├── Providers/
    │   │   └── Systems/
    │   │       ├── Init/              # загрузка, инициализация
    │   │       ├── Input/             # ugui-события → ECS-события
    │   │       ├── Gameplay/          # доход, покупки, оффлайн-доход, престиж
    │   │       ├── View/              # перерисовка UI по событиям изменений
    │   │       └── Persistence/       # сохранение
    │   ├── Economy/                   # формулы, BigNumber, форматирование
    │   ├── Configs/                   # классы ScriptableObject
    │   ├── Services/                  # Save, Time, Config, Analytics
    │   └── Views/
    ├── Editor/                        # ClickToEarn.Editor.asmdef (только Editor)
    │   └── Tools/                     # SaveFileCleaner, импорт баланса
    └── Tests/
        ├── EditMode/                  # ClickToEarn.Tests.EditMode.asmdef — системы и сервисы
        └── PlayMode/                  # ClickToEarn.Tests.PlayMode.asmdef — smoke-тест сцены
```

Правила целевой структуры:
1. Логические системы (`Gameplay/`) **не знают** про `UnityEngine.UI` и View.
2. Только `View/`-системы и `Views/` трогают UI.
3. `Runtime` не ссылается на `Editor`; `Tests` ссылаются на `Runtime`.
4. Каждая папка — отдельный namespace: `ClickToEarn.Ecs.Systems.Gameplay` и т. д.
