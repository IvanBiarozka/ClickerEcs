# Структура проекта

- **Движок:** Unity 6 (`6000.5.0f1`), URP 2D, uGUI + TextMeshPro.
- **Архитектура:** VContainer — корень композиции (сервисы приложения), внутри — ECS на LeoECS Lite; системы получают зависимости через `ecslite-di`, сущности создаются из сцены через UniLeo-Lite.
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
│   │       ├── Infrastructure/        # GameLifetimeScope (VContainer), EcsGame, GameSystems, ApplicationEvents, FrameAllocationMonitor
│   │       ├── Components/            # данные ECS (struct) и ссылки на View (*ViewComponent)
│   │       ├── ComponentProviders/    # MonoProvider<T> для UniLeo (компонент на GameObject → на entity)
│   │       ├── Events/                # запросы игрока и события изменений (struct без полей)
│   │       ├── Extensions/            # EcsPoolExtensions.Raise
│   │       ├── Systems/               # вся игровая логика, namespace = ClickToEarn.Systems.<Папка>
│   │       │   ├── Input/             # BusinessInputSystem — кнопки → запросы
│   │       │   ├── Gameplay/          # Revenue, Unlock, Improve, LevelUp — только данные
│   │       │   ├── Persistence/       # LoadGameSystem, SaveGameSystem
│   │       │   ├── View/              # InitViewsSystem, BusinessViewSystem, MoneyViewSystem
│   │       │   └── Common/            # DelHereSystem<T>
│   │       ├── Data/                  # классы ScriptableObject-конфигов
│   │       ├── Economy/               # EconomyFormulas — чистые формулы баланса
│   │       ├── Attributes/            # атрибуты инспектора (ReadOnly)
│   │       ├── Views/                 # MonoBehaviour-обёртки над UI
│   │       ├── Services/Save/         # SaveService + DTO сохранения
│   │       ├── Services/Timing/       # ITimeService, UnityTimeService
│   │       ├── Editor/                # ClickToEarn.Editor.asmdef — Tools (SaveFileCleaner), Drawers (ReadOnlyDrawer), Build (BuildScript)
│   │       ├── Tests/EditMode/        # ClickToEarn.Tests.EditMode.asmdef — юнит-тесты
│   │       ├── Tests/PlayMode/        # ClickToEarn.Tests.PlayMode.asmdef — smoke-тест сцены Main
│   │       └── ClickToEarn.Runtime.asmdef   # покрывает всё в Scripts/, кроме Editor/ и Tests/
│   ├── DefaultFolders/
│   └── TextMesh Pro/                  # ресурсы TMP (не трогать)
├── Docs/                              # эта документация
├── Builds/                            # результаты сборок (в .gitignore)
├── Packages/manifest.json             # зависимости, включая git-пакеты Leopotam/UniLeo/VContainer
└── ProjectSettings/
```

## Архитектура

### Корень композиции (VContainer)

```
GameLifetimeScope (MonoBehaviour на объекте GameLifetimeScope в Main.unity)
  ├── SaveService            RegisterInstance
  ├── ITimeService           Register<ITimeService, UnityTimeService>(Singleton)
  ├── EcsUguiEmitter         RegisterComponent (поле в инспекторе)
  ├── IApplicationEvents     ApplicationEvents на новом GameObject под scope (OnApplicationPause → event Paused)
  ├── EcsGame                RegisterEntryPoint: IStartable / ITickable / IDisposable
  └── FrameAllocationMonitor RegisterEntryPoint, только DEVELOPMENT_BUILD
```

- `EcsGame` — обычный C#-класс: в `Start` строит мир и системы, в `Tick` вызывает `Run`, в `Dispose` (уничтожение scope / выход) делает финальное сохранение и уничтожает мир. На `IApplicationEvents.Paused` сохраняет прогресс.
- Сервисы из контейнера передаются в ECS через `systems.Inject(...)`; внутри мира системы получают их как `EcsCustomInject<T>`. VContainer не знает про системы, системы не знают про VContainer.
- Список и порядок систем — `GameSystems.AddGameSystems` (общий для `EcsGame` и тестов).

### Сущности

| Сущность | Компоненты | Откуда берётся |
|---|---|---|
| Банк (одна) | `BankComponent`, `MoneyViewComponent`, `LastSaveTimeComponent` (после загрузки) | GameObject `Money` с `BankComponentProvider` + `MoneyViewComponentProvider` |
| Бизнес (N штук) | `RevenueComponent`, `BusinessViewComponent` + временные события | Экземпляр `Business.prefab` с `RevenueComponentProvider` + `BusinessViewComponentProvider` |

- Данные (`RevenueComponent`, `BankComponent`) и ссылки на UI (`*ViewComponent`) — разные компоненты. Логические системы фильтруют только данные, поэтому работают и тестируются без UI.
- **Запросы игрока** (`UnlockBusinessEvent`, `LevelUpBusinessEvent`, `SmallImproveBusinessEvent`, `HugeImproveBusinessEvent`) вешаются на сущность бизнеса и удаляются системой, которая их обработала.
- **События изменений** (`BusinessChangedEvent`, `BalanceChangedEvent`) читают View-системы, удаляет `DelHereSystem<T>` в конце кадра.
- `SaveGameEvent` удаляет `SaveGameSystem`.
- Все события добавляются через `pool.Raise(entity)` (`Extensions/EcsPoolExtensions`), повторное добавление за кадр безопасно.

### Порядок систем (`GameSystems.AddGameSystems`)

```
PreInit: WorldInitSystem (UniLeo, добавляется ConvertScene) — создаёт сущности из сцены
Init:    LoadGameSystem → InitViewsSystem → BusinessInputSystem
Run:     RevenueSystem → UnlockBusinessSystem → ImproveBusinessSystem → LevelUpBusinessSystem   // gameplay
         → SaveGameSystem                                                                       // persistence
         → BusinessViewSystem → MoneyViewSystem                                                 // view
         → DelHereSystem<BusinessChangedEvent> → DelHereSystem<BalanceChangedEvent>             // cleanup
Destroy: BusinessInputSystem (отписка кнопок) → SaveGameSystem (финальное сохранение)
```

Порядок важен:
- `LoadGameSystem` раньше `InitViewsSystem`: первая отрисовка уже по загруженным данным.
- `SaveGameSystem` после всех систем покупок, чтобы поймать `SaveGameEvent` этого кадра.
- View-системы после gameplay, `DelHereSystem` — самыми последними.

### Поток одного действия (пример: Level Up)

```
Button.onClick (подписка из BusinessInputSystem)
  → _levelUpPool.Raise(entity)                              // запрос на сущности бизнеса
  → LevelUpBusinessSystem: проверка денег и максимума, level++, списание,
      Raise(BusinessChangedEvent, BalanceChangedEvent на банке, SaveGameEvent), Del(LevelUpBusinessEvent)
  → SaveGameSystem: снимок всех бизнесов и банка → SaveService.Save → Del(SaveGameEvent)
  → BusinessViewSystem / MoneyViewSystem: перерисовка по событиям
  → DelHereSystem: удаление BusinessChangedEvent / BalanceChangedEvent
```

### Сервисы

| Сервис | Внедряется | Зачем |
|---|---|---|
| `SaveService` | `EcsCustomInject<SaveService>` | Чтение/запись `save.json` |
| `ITimeService` (`UnityTimeService`) | `EcsCustomInject<ITimeService>` | `DeltaTime`; в тестах — `FakeTimeService` с фиксированным шагом |

## Сборки (asmdef)

| Сборка | Папка | Ссылки | Платформы |
|---|---|---|---|
| `ClickToEarn.Runtime` | `Scripts/` | `Leopotam.EcsLite`, `Leopotam.EcsLite.Di`, `Leopotam.EcsLite.Unity.Ugui`, `VContainer`, `Unity.TextMeshPro`, `UnityEngine.UI` | все |
| `ClickToEarn.Editor` | `Scripts/Editor/` | `ClickToEarn.Runtime`, `Leopotam.EcsLite` (провайдеры UniLeo) | Editor |
| `ClickToEarn.Tests.EditMode` | `Scripts/Tests/EditMode/` | Runtime + ECS + TMP/UI + TestRunner, `nunit.framework.dll` | Editor, `UNITY_INCLUDE_TESTS` |
| `ClickToEarn.Tests.PlayMode` | `Scripts/Tests/PlayMode/` | Runtime + `VContainer` + TMP/UI + TestRunner, `nunit.framework.dll` | все, `UNITY_INCLUDE_TESTS` |

UniLeo-Lite своей сборки не имеет: через `asmref` его код компилируется **внутрь** `Leopotam.EcsLite`, поэтому отдельная ссылка не нужна.

## Тесты

- Тесты лежат в `Scripts/Tests/EditMode`, базовый класс `EcsTestBase` создаёт свежий мир и временную папку сохранений на каждый тест.
- `TestObjects` собирает `BusinessDataContainer`, а для тестов View/ввода — `BusinessView` / `MoneyView` с заполненными полями (через `SerializedObject`). Тесты логики View не создают; View прикрепляется через `AttachBusinessView` / `AttachMoneyView`.
- Время в тестах — `FakeTimeService` (`TimeService.DeltaTime = 0.5f`).
- Запуск в редакторе: **Window → General → Test Runner → EditMode → Run All**.
- Запуск из терминала (редактор с этим проектом должен быть закрыт):
  ```bash
  /Applications/Unity/Hub/Editor/6000.5.0f1/Unity.app/Contents/MacOS/Unity -batchmode \
    -projectPath . -runTests -testPlatform EditMode -testResults results.xml -logFile -
  ```
- PlayMode: то же с `-testPlatform PlayMode`. Если редактор падает в Burst-компиляторе при входе в Play Mode (наблюдалось на 6000.5.0f1), добавить флаг `-burst-disable-compilation`; наш код Burst не использует.
- PlayMode-тест запускает настоящую сцену: перед тестом он убирает локальный `save.json` в сторону, а после теста возвращает обратно.

## GC-аллокации в кадре

Цель: обычный кадр (доход идёт, ничего не покупается) не выделяет управляемую память. Покупки могут выделять (форматирование строк в `BusinessView`, JSON-сохранение).

- **`GcAllocationTests` (EditMode)** — весь конвейер `GameSystems` с настоящими View, после прогрева кадр проверяется `Is.Not.AllocatingGCMemory()`. Кадры, где переписывается текст TMP, в редакторе не проверяются: `TMP_Text.SetText` выделяет память **только в редакторе** (`#if UNITY_EDITOR m_text = ...` для инспектора).
- **`FrameAllocationMonitor` (только Development-сборка)** — читает счётчик `GC Allocated In Frame` и раз в 5 с пишет в лог `[FrameAllocationMonitor] N/M frames allocated, ...`. Кадр сразу после собственного лога пропускается.
- Как проверить игру целиком:
  ```bash
  Unity -batchmode -burst-disable-compilation -projectPath . -executeMethod ClickToEarn.Build.BuildScript.BuildDevelopmentMac -logFile -
  Builds/DevelopmentMac/ClickToEarn.app/Contents/MacOS/ClickToEarn -batchmode -nographics -logFile player.log
  grep FrameAllocationMonitor player.log
  ```
  Последний прогон (декабрь 2026): **0 из ~100 000 кадров** с аллокациями. Самопроверка (без пропуска кадра после лога) показывает аллокации самого лога, то есть счётчик рабочий.
  Сборка пишет в тот же `save.json`, что и редактор, — перед запуском сохраните его копию.
  Сборка также может пересохранить настройки URP/ProjectSettings — эти изменения не коммитить.

### Сохранения

- Файл: `Application.persistentDataPath/save.json` (`JsonUtility`).
- Когда пишется: после каждой покупки, при `OnApplicationPause(true)` (через `IApplicationEvents.Paused`) и в `EcsGame.Dispose`.
- Бизнесы сопоставляются по `BusinessDataContainer.Id` (поле `id` в `BusinessSaveData`). Сейвы без ID (старый формат) загружаются по порядку фильтра.
- `Id` — это **GUID ассета** из его `.meta`. `OnValidate` (только в редакторе) держит их равными: новый ассет получает ID сам, дубликат (Ctrl+D) — свой, ручная правка откатывается. В инспекторе поле только для чтения (`[ReadOnly]` + `ReadOnlyDrawer`).
- Чем это грозит: если потерять или пересоздать `.meta` конфига, GUID и ID изменятся, и прогресс этого бизнеса потеряется. Конфиги перемещать и переименовывать только в редакторе Unity или через `git mv` вместе с `.meta`.

## Правила структуры

1. Логические системы (`Systems/Gameplay/`) **не знают** про `UnityEngine.UI` и View.
2. Только `Systems/View/`, `Systems/Input/` и `Views/` трогают UI.
3. `Runtime` не ссылается на `Editor`; `Tests` ссылаются на `Runtime`.
4. Каждая папка — отдельный namespace: `ClickToEarn.Systems.Gameplay` и т. д.
5. Сервисы уровня приложения регистрируются в `GameLifetimeScope`; системы получают их только через `ecslite-di`.

Возможные следующие шаги по структуре (не запланированы): разделить `Scripts/` на `Runtime/` и `Editor/` верхнего уровня, объединить ECS-папки (`Components`, `Events`, `ComponentProviders`, `Systems`) под `Ecs/`.
