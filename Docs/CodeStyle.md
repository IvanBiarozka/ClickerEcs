# Code Style

Правила основаны на том, как уже написан код проекта, плюс общепринятые конвенции C#/Unity. Новый код пишем по этим правилам; старый приводим к ним по мере правки (без отдельных «косметических» коммитов на весь проект).

## 1. Форматирование

- Отступ — 4 пробела, без табов. Кодировка UTF-8, перевод строки LF.
- Фигурные скобки — **на новой строке** (Allman) для namespace, типов, методов и блоков.
- Блочный namespace (`namespace ClickToEarn.Systems { ... }`), один тип верхнего уровня на файл, имя файла = имя типа.
- Guard clause без скобок допустим **только** для однострочного `return` / `continue` / `break`:
  ```csharp
  if (save == null)
      return;
  ```
  Во всех остальных случаях — скобки.
- Пробел после ключевых слов: `if (`, `foreach (`, не `if(`.
- Короткие методы View допускается писать expression-bodied (`=>`).
- Длина строки — до ~120 символов; длинные формулы переносить по операторам.
- Пустая строка между методами; `using` — в начале файла, сначала `System.*`, потом остальные по алфавиту, неиспользуемые удалять.

## 2. Именование

| Что | Стиль | Пример |
|---|---|---|
| Namespace | `ClickToEarn.<Папка>` | `ClickToEarn.Systems` |
| Класс, struct, метод, свойство, событие C# | PascalCase | `SaveService`, `LevelUpPrice` |
| Интерфейс | `I` + PascalCase | `ITimeService` |
| Приватное поле | `_camelCase` | `_revenuePool` |
| Поле `[SerializeField] private` | camelCase без `_` | `lockPanel`, `revenueText` |
| Публичное поле struct-компонента | camelCase | `bankBalance`, `isAvailable` |
| Константа | PascalCase | `FileName` |
| Локальная переменная, параметр | camelCase | `bankEntity` |
| bool | префикс `is/has/can` | `isSmallImproved` |

Публичные свойства MonoBehaviour — **PascalCase**. Известное исключение, которое нужно исправить: `BusinessView.smallImprovementButton` и соседние кнопки.

Суффиксы ECS-типов обязательны:

| Тип | Суффикс | Пример |
|---|---|---|
| Компонент-данные | `Component` | `RevenueComponent` |
| One-frame событие | `Event` | `LevelUpBusinessEvent` |
| Система | `System` | `RevenueSystem` |
| Провайдер UniLeo | `ComponentProvider` | `BankComponentProvider` |
| View (MonoBehaviour UI) | `View` | `MoneyView` |
| Конфиг (ScriptableObject) | `DataContainer` / `Config` | `BusinessDataContainer` |
| DTO сохранения | `SaveData` | `GameSaveData` |

Сущность в `foreach` называем по смыслу, а не `i`/`e`: `bankEntity`, `businessEntity`.

## 3. Правила ECS

### Компоненты
- Только `struct`, только данные. Допускаются вычисляемые свойства без побочных эффектов, но формулы экономики лучше выносить в отдельный статический класс (см. Roadmap).
- Компонент, который ставится через инспектор (UniLeo), помечается `[Serializable]` и имеет публичные поля.
- Не хранить ссылки на View в компонентах данных — для этого отдельный компонент-ссылка (`BusinessViewComponent`, `MoneyViewComponent`), который читают только View- и Input-системы.

### События
- `struct` без полей (тег) или с минимальными данными.
- Вешаются на сущность, к которой относятся (бизнес), а не создают новую сущность без нужды.
- Добавлять события через `pool.Raise(entity)` (не `Add`): повторный raise за кадр безопасен.
- **Запрос игрока** (`*BusinessEvent`) удаляет система, которая его обрабатывает, в конце своего `Run`.
- **Событие изменения** (`*ChangedEvent`), которое читают несколько систем, удаляет `DelHereSystem<T>`, зарегистрированная после последнего читателя.

### Системы
- Одна система — одна ответственность. Имя отвечает на вопрос «что делает»: `UnlockBusinessSystem`.
- Зависимости — только через `ecslite-di`, поля `private readonly` с инициализатором `= default`:
  ```csharp
  private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
  private readonly EcsPoolInject<BankComponent> _bankPool = default;
  private readonly EcsCustomInject<SaveService> _saveService = default;
  ```
  Порядок полей: фильтры → пулы → custom/shared.
- Компоненты читаем/пишем через `ref` (`ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);`), только чтение — `ref readonly`.
- Внутри `Run` не аллоцировать: никаких `new` для ссылочных типов, LINQ, лямбд-замыканий, конкатенации строк каждый кадр.
- Порядок систем в `GameSystems.AddGameSystems` — часть логики. Меняя его, обновлять [ProjectStructure.md](ProjectStructure.md).
- Новая система кладётся в подпапку `Systems/` по роли (`Input`, `Gameplay`, `Persistence`, `View`, `Common`), namespace = папка.
- `Run` не выделяет управляемую память в обычном кадре; это проверяют `GcAllocationTests` и `FrameAllocationMonitor` в Development-сборке. Аллокации допустимы только в кадрах покупок/сохранения.
- Система, которой нужен `Destroy` (отписки, финальное сохранение), реализует `IEcsDestroySystem` и снимает **все** подписки, которые повесила в `Init`.

### View
- MonoBehaviour без игровой логики: принимает готовые значения и отображает их (`SetLevelText(int level)`).
- Сеттеры идемпотентны (`SetUnlocked(bool)`, а не `UnlockBusiness()`), чтобы View-система могла перерисовать всё состояние по любому изменению.
- Логические системы не вызывают View. Только View-системы (рисуют) и Input-системы (подписываются на кнопки).
- Форматирование валюты — в одном месте (будущий `MoneyFormatter`), не дублировать `$"{x:F1}$"` по View.

### Панели UI
- Панель = MonoBehaviour-View + компонент-ссылка `*ViewComponent` + провайдер, `ConvertToEntity` на **всегда активном** корне (UniLeo не видит выключенные объекты; скрываемое окно — дочерний объект).
- Кнопки панели подписывает отдельная Input-система (`*InputSystem`) и превращает клик в запрос на нужной сущности.
- Если состояние меняется каждый кадр (отсчёты, ожидаемые очки), View-система вызывает `Render(...)` каждый кадр, а View сравнивает значения с показанными и пишет текст только при изменении. Если состояние меняется по событиям, View-система реагирует на событие (`*ChangedEvent`, `*UnlockedEvent`).
- Деньги в UI — через `MoneyFormatter`. Текст, который может меняться часто (каждый кадр или при каждой покупке менеджера), — через `CachedText`: `_text.Begin().Append("Level: ").AppendInt(level).Commit()`. `$"..."` и `MoneyFormatter.ToString` — только для редких обновлений.

### Настройки
- Числа, которые может захотеть поменять геймдизайнер, — в `GameConfig` (общие) или `BusinessDataContainer` (по бизнесу), не константами в системах.
- Новое поле конфига дописывать и в ассет (`Data/GameConfig.asset`), чтобы значение было видно в diff, а не только в инициализаторе.

## 4. Unity

- Сериализация: `[SerializeField] private` поле или `[field: SerializeField] public X Prop { get; private set; }`. Публичные изменяемые поля в MonoBehaviour — нет.
- Атрибуты валидации на конфигах: `[Min]`, `[Header]`, `[Tooltip]`. Поля, которые заполняются автоматически, помечать `[ReadOnly]` (для автосвойства — `[field: ReadOnly]`) и заполнять в `OnValidate` под `#if UNITY_EDITOR`.
- Editor-код — только в editor-сборке (папка `Editor` / asmdef с платформой Editor) или под `#if UNITY_EDITOR`.
- Не использовать `Find*`, `GetComponent` в `Update`; ссылки — через инспектор или DI.
- Все игровые скрипты — в `Assets/_Project`. Сторонние ассеты — вне `_Project`.
- Переименовывая/перемещая файлы, перемещать вместе с `.meta` (или делать это в редакторе Unity).
- Изменения сцены/префабов, которые делаются кодом, — одноразовым editor-скриптом (`Scripts/Editor/Migrations/…`, запуск через `-executeMethod`), который **удаляется** после применения; результат проверять снимком (`SceneCapture`) и коммитить вместе с кодом фичи. Ручные правки YAML — только для точечных значений (цвет, позиция).

## 4а. VContainer

- Сервисы уровня приложения регистрируются только в `GameLifetimeScope.Configure`. Интерфейс — через `Register<IFoo, Foo>`, MonoBehaviour — через `RegisterComponent*`.
- Классы, которые создаёт контейнер, получают зависимости **через конструктор**, конструктор помечается `[Inject]` (атрибут наследует `[Preserve]`, чтобы IL2CPP не вырезал его).
- Обычные C#-классы с жизненным циклом — точки входа (`IStartable`, `ITickable`, `IDisposable`) через `RegisterEntryPoint`, а не MonoBehaviour.
- ECS-системы не получают ничего из контейнера напрямую: сервис передаётся в `systems.Inject(...)` в `EcsGame` и читается в системе через `EcsCustomInject<T>`.

## 5. Комментарии

- XML-doc (`/// <summary>`) — на публичных типах систем и сервисов: **зачем** система нужна и где стоит в порядке выполнения.
- Внутри методов — только неочевидное (почему, а не что).
- Закомментированный код не коммитим (пример на удаление — блок «Manual injection» в `RevenueSystem`).
- Язык комментариев — английский (как в текущем коде); документация в `Docs/` — русский.

## 6. Ошибки и логирование

- Ошибки I/O ловить в сервисе, логировать `Debug.LogWarning($"[ServiceName] ...")` и возвращать безопасное значение (как `SaveService.Load` → `null`).
- В горячих путях (`Run`) — никаких `Debug.Log`.
- Не глушить исключения в игровой логике: в DEBUG LeoECS бросает исключения на неверное использование пулов — это помогает ловить баги.

## 7. Тесты

- Тестовые сборки: `ClickToEarn.Tests.EditMode` (`Scripts/Tests/EditMode`), в будущем `ClickToEarn.Tests.PlayMode`.
- ECS-тесты наследуются от `EcsTestBase`: сначала создать сущности (`CreateBank`, `CreateBusiness`), потом `InitSystems(...)`, потом `Systems.Run()`.
- Временные файлы — только во временной папке теста, никогда в `persistentDataPath`.
- Имя теста: `Method_Condition_ExpectedResult` — `Run_EnoughMoney_LevelIncreased`.
- Структура Arrange / Act / Assert, мир создаётся и уничтожается в каждом тесте (`[SetUp]`/`[TearDown]`).

## 8. Git

- Сообщения коммитов — на английском, в повелительном наклонении, кратко: `Fix doubled revenue multiplier`, `Add offline income system`.
- Одна логическая правка — один коммит. Не смешивать рефакторинг и фичу.
- Ветки: `feature/<name>`, `fix/<name>`; `master` — всегда собирающийся.
