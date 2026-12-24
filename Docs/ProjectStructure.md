# Структура проекта

- **Движок:** Unity 6 (`6000.5.0f1`), URP 2D, uGUI + TextMeshPro.
- **Архитектура:** VContainer — корень композиции (сервисы приложения), внутри — ECS на LeoECS Lite; системы получают зависимости через `ecslite-di`, сущности создаются из сцены через UniLeo-Lite.
- **Корневой namespace:** `ClickToEarn`.

## Текущее дерево

```
ClickerEcs/
├── Assets/
│   ├── _Project/                      # весь код и контент игры
│   │   ├── Data/                      # BusinessData1/2.asset (бизнесы), GameConfig.asset (общие настройки)
│   │   │   └── Balance/               # businesses.csv — таблица баланса (Tools → Balance)
│   │   ├── Prefabs/                   # Business.prefab — карточка бизнеса (чистый View, создаётся из кода)
│   │   ├── Scenes/                    # Main.unity — единственная сцена
│   │   └── Scripts/
│   │       ├── Infrastructure/        # GameLifetimeScope (VContainer), EcsGame, GameSystems, ApplicationEvents, FrameAllocationMonitor
│   │       ├── Components/            # данные ECS (struct) и ссылки на View (*ViewComponent)
│   │       ├── ComponentProviders/    # MonoProvider<T> для UniLeo (компонент на GameObject → на entity)
│   │       ├── Events/                # запросы игрока и события изменений (struct без полей)
│   │       ├── Extensions/            # EcsPoolExtensions.Raise
│   │       ├── Systems/               # вся игровая логика, namespace = ClickToEarn.Systems.<Папка>
│   │       │   ├── Input/             # кнопки → запросы (бизнесы, престиж, награда)
│   │       │   ├── Gameplay/          # доход, покупки, менеджеры, престиж, награда, достижения — только данные
│   │       │   ├── Persistence/       # Load, Save, Autosave
│   │       │   ├── View/              # перерисовка UI по событиям и состоянию
│   │       │   └── Common/            # DelHereSystem<T>
│   │       ├── Data/                  # BusinessDataContainer, GameConfig, AchievementDefinition
│   │       ├── Economy/               # EconomyFormulas, MoneyFormatter, DailyRewardRules — чистые функции
│   │       ├── Attributes/            # атрибуты инспектора (ReadOnly)
│   │       ├── Views/                 # MonoBehaviour-обёртки над UI
│   │       ├── Services/Save/         # SaveService + DTO сохранения
│   │       ├── Services/Timing/       # ITimeService, UnityTimeService
│   │       ├── Editor/                # ClickToEarn.Editor.asmdef — Tools (SaveFileCleaner, SceneCapture), Balance (CSV), Build, Drawers
│   │       ├── Tests/EditMode/        # ClickToEarn.Tests.EditMode.asmdef — юнит-тесты
│   │       ├── Tests/PlayMode/        # ClickToEarn.Tests.PlayMode.asmdef — smoke-тесты сцены Main
│   │       └── ClickToEarn.Runtime.asmdef   # покрывает всё в Scripts/, кроме Editor/ и Tests/
│   ├── DefaultFolders/
│   └── TextMesh Pro/                  # ресурсы TMP (не трогать)
├── Docs/                              # эта документация
├── Builds/                            # результаты сборок (в .gitignore)
├── Packages/manifest.json             # зависимости: LeoECS (по хешу коммита), VContainer (тег)
├── Packages/com.voody.unileo.lite/    # встроенная изменённая копия UniLeo-Lite
└── ProjectSettings/
```

## Архитектура

### Корень композиции (VContainer)

```
GameLifetimeScope (MonoBehaviour на объекте GameLifetimeScope в Main.unity)
  ├── GameConfig             RegisterInstance (поле в инспекторе → Data/GameConfig.asset)
  ├── SaveService            RegisterInstance
  ├── ITimeService           Register<ITimeService, UnityTimeService>(Singleton)
  ├── EcsUguiEmitter         RegisterComponent (поле в инспекторе)
  ├── IBusinessViewFactory   RegisterInstance(BusinessViewFactory(префаб, контейнер)) — поля в инспекторе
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
| Банк (одна) | `BankComponent` (баланс, `totalEarned`, `earnedSinceReset`), `MoneyViewComponent`, `PrestigeComponent`, `DailyRewardComponent`, `LastSaveTimeComponent` (если был сейв) | Объект `Money` (`BankComponentProvider`, `MoneyViewComponentProvider`); остальное добавляют `InitGameStateSystem` и `LoadGameSystem` |
| Бизнес (по одному на `GameConfig.Businesses`) | `RevenueComponent` (уровень, открыт, апгрейды, менеджер), `BusinessViewComponent`, `BusinessStartStateComponent` | `SpawnBusinessesSystem`: сущность из конфига, карточка — `IBusinessViewFactory` (экземпляр `Business.prefab` в `BusinessList`); стартовое состояние — `InitGameStateSystem` |
| Достижение (по одному на определение) | `AchievementComponent` (индекс определения, выполнено) | `InitAchievementsSystem` из `GameConfig.Achievements` |
| Панель UI (по одной) | `PrestigeViewComponent` / `DailyRewardViewComponent` / `AchievementsViewComponent` / `OfflineIncomeViewComponent` | Объекты на Canvas с провайдерами |

- Данные и ссылки на UI (`*ViewComponent`) — разные компоненты. Логические системы фильтруют только данные, поэтому работают и тестируются без UI.
- **Запросы игрока** — `UnlockBusinessEvent`, `LevelUpBusinessEvent`, `SmallImproveBusinessEvent`, `HugeImproveBusinessEvent`, `HireManagerEvent` (на бизнесе), `PrestigeEvent`, `ClaimDailyRewardEvent` (на банке). Удаляет система, которая обрабатывает.
- **События изменений** — `BusinessChangedEvent`, `BalanceChangedEvent`, `OfflineIncomeEarnedEvent`, `AchievementUnlockedEvent`. Читают View-системы, удаляет `DelHereSystem<T>` в конце кадра.
- `SaveGameEvent` (на любой сущности) удаляет `SaveGameSystem`.
- Все события добавляются через `pool.Raise(entity)` (`Extensions/EcsPoolExtensions`), повторное добавление за кадр безопасно.

### Порядок систем (`GameSystems.AddGameSystems`)

```
PreInit: WorldInitSystem (UniLeo, ConvertScene)          — сущности из сцены
Init:    SpawnBusinessesSystem                            — бизнесы и их карточки из GameConfig.Businesses
         → InitGameStateSystem → InitAchievementsSystem   — компоненты, которых нет в сцене; стартовое состояние
         → LoadGameSystem → OfflineIncomeSystem           — сейв, доход за время отсутствия
         → InitViewsSystem                                — пометить всё изменённым для первой отрисовки
         → BusinessInputSystem → PrestigeInputSystem → DailyRewardInputSystem   — подписки на кнопки
Run:     RevenueSystem → Unlock → Improve → LevelUp → HireManager → ManagerSystem
         → PrestigeSystem → DailyRewardSystem → AchievementSystem                // gameplay
         → AutosaveSystem → SaveGameSystem                                       // persistence
         → BusinessView → MoneyView → OfflineIncomeView → PrestigeView
         → DailyRewardView → AchievementsView                                    // view
         → DelHereSystem<BusinessChanged / BalanceChanged / OfflineIncomeEarned / AchievementUnlocked>
Destroy: Input-системы (отписка кнопок) → SaveGameSystem (финальное сохранение)
```

Порядок важен:
- Стартовое состояние запоминается **до** загрузки сейва — к нему возвращает престиж.
- `OfflineIncomeSystem` после загрузки (нужны уровни, престиж и время сейва), до первой отрисовки.
- Покупки игрока раньше `ManagerSystem`; `AchievementSystem` после всех изменений кадра.
- `SaveGameSystem` после всех систем, которые просят сохранение; View-системы после gameplay; `DelHereSystem` — последними.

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

### Экономика

| Что | Формула / правило | Где |
|---|---|---|
| Доход бизнеса | `level × RevenuePerSecond × (1 + small% + huge%)` | `EconomyFormulas.RevenuePerSecond` |
| Общий доход | сумма открытых бизнесов × `(1 + очки престижа × 10%)` | `IncomeQueries` |
| Цена уровня | `PriceToOpen × PriceGrowth^level` | `EconomyFormulas.LevelUpPrice` |
| Очки престижа за сброс | `floor(√(earnedSinceReset / 1000))` | `EconomyFormulas.PrestigePointsFor` |
| Оффлайн-доход | общий доход × время с сейва, ≤ 8 ч, ≥ 60 с | `OfflineIncomeSystem` |
| Ежедневная награда | `max(100, доход за 30 мин) × день серии` (до 7), раз в сутки UTC | `DailyRewardRules` |
| Формат денег | `999.9 / 1.23K / 45.6M / 1.00T / 1.00aa…`, вниз, без аллокаций | `MoneyFormatter` |

Все числа настройки — в `Data/GameConfig.asset` и конфигах бизнесов (`Tools → Balance` для таблицы).

### Интерфейс (Main.unity, 1920×1080)

| Элемент | Где | Скрипт |
|---|---|---|
| Деньги | слева сверху | `MoneyView` |
| Ежедневная награда | сверху по центру | `DailyRewardView` |
| Престиж | справа сверху | `PrestigeView` |
| Карточки бизнесов + «Hire manager» под ними | центр, горизонтальный ScrollRect `BusinessList` (карточки создаются в `Content`) | `BusinessView` (префаб `Business`) |
| Достижения | снизу по центру | `AchievementsView` |
| «While you were away» | модальное окно поверх всего (последний ребёнок Canvas) | `OfflineIncomeView` |

Снимки интерфейса:
- без Play Mode (только то, что лежит в сцене): **Tools → Debug → Capture Main Scene UI** (`SceneCapture`);
- запущенной игры (с созданными карточками и живыми данными): `Explicit`-тест `MainSceneSmokeTests.CaptureScreenshot`:
  ```bash
  CAPTURE_PATH=runtime.png Unity -batchmode -burst-disable-compilation -projectPath . -runTests -testPlatform PlayMode \
    -testFilter MainSceneSmokeTests.CaptureScreenshot -testResults capture.xml
  ```

### Как добавить бизнес

1. Строка в `Data/Balance/businesses.csv` (новое имя в колонке `asset`) → **Tools → Balance → Import Businesses From CSV** — создаст `BusinessDataN.asset` с GUID-идентификатором.
2. Добавить ассет в `GameConfig.Businesses` в нужное место списка.
3. Всё: карточка появится в списке, сохранение подхватит бизнес по id. `GameConfigAssetTests` проверит, что конфиг не повторяется.

### Сервисы

| Сервис | Внедряется | Зачем |
|---|---|---|
| `GameConfig` | `EcsCustomInject<GameConfig>` | Настройки: автосохранение, оффлайн-доход, престиж, награда, достижения |
| `SaveService` | `EcsCustomInject<SaveService>` | Чтение/запись `save.json` |
| `ITimeService` (`UnityTimeService`) | `EcsCustomInject<ITimeService>` | `DeltaTime`, `UtcNow`; в тестах — `FakeTimeService` с фиксированным шагом и часами |

## Сборки (asmdef)

| Сборка | Папка | Ссылки | Платформы |
|---|---|---|---|
| `ClickToEarn.Runtime` | `Scripts/` | `Leopotam.EcsLite`, `Leopotam.EcsLite.Di`, `Leopotam.EcsLite.Unity.Ugui`, `VContainer`, `Unity.TextMeshPro`, `UnityEngine.UI` | все |
| `ClickToEarn.Editor` | `Scripts/Editor/` | `ClickToEarn.Runtime`, `Leopotam.EcsLite` (провайдеры UniLeo), `Unity.TextMeshPro`, `UnityEngine.UI` | Editor |
| `ClickToEarn.Tests.EditMode` | `Scripts/Tests/EditMode/` | Runtime + Editor (инструменты баланса) + ECS + TMP/UI + TestRunner, `nunit.framework.dll` | Editor, `UNITY_INCLUDE_TESTS` |
| `ClickToEarn.Tests.PlayMode` | `Scripts/Tests/PlayMode/` | Runtime + `VContainer` + TMP/UI + TestRunner, `nunit.framework.dll` | все, `UNITY_INCLUDE_TESTS` |

UniLeo-Lite своей сборки не имеет: через `asmref` его код компилируется **внутрь** `Leopotam.EcsLite`, поэтому отдельная ссылка не нужна.

## Тесты

- Тесты лежат в `Scripts/Tests/EditMode`, базовый класс `EcsTestBase` создаёт свежий мир и временную папку сохранений на каждый тест.
- `TestObjects` собирает `BusinessDataContainer`, а для тестов View/ввода — `BusinessView` / `MoneyView` с заполненными полями (через `SerializedObject`). Тесты логики View не создают; View прикрепляется через `AttachBusinessView` / `AttachMoneyView`.
- Время в тестах — `FakeTimeService` (`TimeService.DeltaTime = 0.5f`, `TimeService.UtcNow = ...`); конфиг — `Config` с настройками по умолчанию, меняется через `TestObjects.SetConfigValue` / `SetAchievements`.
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
  Последний прогон (декабрь 2026, со всеми фичами этапа 3, ~45 с): кадры с аллокациями — только два ожидаемых разовых случая:
  - ~10 с: 4.5 KB — деньги дошли до `10.0$`, текст стал длиннее, и TMP один раз увеличил внутренние буферы;
  - ~30 с: 13 KB — автосохранение (JSON).
  Остальные ~450 000 кадров — 0 B. Самопроверка (без пропуска кадра после лога) показывает аллокации самого лога, то есть счётчик рабочий.
- **Нагрузочная проверка «менеджер покупает каждый кадр»** (декабрь 2026): во временно изменённых конфигах `MaxLevel = 100000000`, `PriceGrowth = 1.0000001`, сейв с менеджерами и балансом 1e15, Development-сборка, 27 с. До `CachedText` — аллокации в **каждом** кадре (~180 B, ~8 MB за 5 с: интерполяция строк в карточке, ежедневной награде и престиже). После — **6 из ~130 000** кадров (разовый рост буферов TMP при новом разряде числа и сохранения после достижений). Конфиги после прогона возвращаются (`git checkout`).
- Правило: текст, который может меняться часто, — через `Views/CachedText` (буфер символов + `SetCharArray`, запись только при изменении). Интерполяция строк — только для редких обновлений (достижения, окно оффлайн-дохода).
  Сборка пишет в тот же `save.json`, что и редактор, — перед запуском сохраните его копию.
  Сборка также может пересохранить настройки URP/ProjectSettings — эти изменения не коммитить.

### Сохранения

- Файлы в `Application.persistentDataPath`: `save.json` (основной), `save.json.bak` (предыдущее сохранение), `save.json.tmp` (только во время записи). Формат — `JsonUtility`.
- **Запись** (`SaveService.Save`): новое состояние → `.tmp`, текущий `save.json` → копия в `.bak`, затем `.tmp` переименовывается в `save.json`. Сбой в любой момент не оставляет недописанный основной файл. `File.Replace` не используется: его может не быть на файловой системе WebGL.
- **Чтение** (`SaveService.Load`): `save.json` → `.tmp` (остаётся только при сбое между удалением и переименованием) → `.bak`; пропускаются отсутствующие и нечитаемые файлы, с предупреждением в лог.
- **Версии** (`SaveMigrations`): `GameSaveData.version`, текущая — 1 (0 — сейвы до введения версий). Загрузка доводит старые версии до текущей; более новая версия загружается с предупреждением. Как добавить миграцию — в комментарии к `SaveMigrations`.
- Когда пишется: после покупок, престижа, награды и новых достижений; раз в 30 с (`AutosaveSystem`); после начисления оффлайн-дохода; при `OnApplicationPause(true)` (через `IApplicationEvents.Paused`) и в `EcsGame.Dispose`.
- Что пишется: бизнесы (уровень, открыт, апгрейды, менеджер), баланс и заработки, престиж, ежедневная награда, id выполненных достижений, время сохранения. Новые поля старых сейвов загружаются значениями по умолчанию.
- Бизнесы сопоставляются по `BusinessDataContainer.Id` (поле `id` в `BusinessSaveData`). Сейвы без ID (старый формат) загружаются по порядку фильтра.
- `Id` — GUID ассета, **взятый один раз и замороженный**. `OnValidate` (только в редакторе) заменяет его на текущий GUID, только если ID пустой (новый ассет), не похож на GUID (правка вручную) или уже есть у другого конфига (дубликат через Ctrl+D). В инспекторе поле только для чтения (`[ReadOnly]` + `ReadOnlyDrawer`).
- Если `.meta` конфига потеряется или пересоздастся, GUID изменится, а ID останется прежним, и прогресс сохранится. Перемещать конфиги всё равно лучше в редакторе или через `git mv` вместе с `.meta`.

## Правила структуры

1. Логические системы (`Systems/Gameplay/`) **не знают** про `UnityEngine.UI` и View.
2. Только `Systems/View/`, `Systems/Input/` и `Views/` трогают UI.
3. `Runtime` не ссылается на `Editor`; `Tests` ссылаются на `Runtime`.
4. Каждая папка — отдельный namespace: `ClickToEarn.Systems.Gameplay` и т. д.
5. Сервисы уровня приложения регистрируются в `GameLifetimeScope`; системы получают их только через `ecslite-di`.

Возможные следующие шаги по структуре (не запланированы): разделить `Scripts/` на `Runtime/` и `Editor/` верхнего уровня, объединить ECS-папки (`Components`, `Events`, `ComponentProviders`, `Systems`) под `Ecs/`.
