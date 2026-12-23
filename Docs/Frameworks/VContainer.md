# VContainer

- **Репозиторий:** https://github.com/hadashiA/VContainer
- **Документация:** https://vcontainer.hadashikick.jp
- **Пакет (закреплён тегом):** `"jp.hadashikick.vcontainer": "https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer#1.19.0"`
- **Сборка:** `VContainer`. Namespace: `VContainer`, `VContainer.Unity`
- **Лицензия:** MIT

Быстрый DI-контейнер для Unity. В проекте он **корень композиции**: создаёт сервисы уровня приложения и запускает ECS-мир. Внутри мира зависимости по-прежнему раздаёт `ecslite-di` (см. [LeoEcsLiteDi.md](LeoEcsLiteDi.md)).

Версия 1.19.0 (июль 2026) выбрана как последняя проверенная временем. На момент подключения 1.20.0 вышла всего неделю назад. Обновлять — сменой тега в `manifest.json`.

## LifetimeScope

`LifetimeScope` — MonoBehaviour на сцене. В `Awake` он строит контейнер, вызывая `Configure`, а в `OnDestroy` уничтожает его и вызывает `Dispose` у созданных объектов.

```csharp
public sealed class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<ITimeService, UnityTimeService>(Lifetime.Singleton);
        builder.RegisterEntryPoint<EcsGame>();
    }
}
```

- `autoRun` (по умолчанию `true`) — строить контейнер в `Awake`.
- `parentReference` — родительский scope: дочерний видит регистрации родителя. Пригодится, если появится общий для нескольких сцен «проектный» scope.

## Регистрация

| Метод | Что делает |
|---|---|
| `Register<T>(Lifetime)` | Контейнер создаёт `T` через конструктор |
| `Register<IFoo, Foo>(Lifetime)` или `.As<IFoo>()` | Регистрация под интерфейсом |
| `RegisterInstance(obj)` | Готовый объект (нужен, если конструктор нельзя разрешить, например с `string`) |
| `RegisterComponent(component)` | Существующий MonoBehaviour (например, ссылка из инспектора) |
| `RegisterComponentInHierarchy<T>()` | Найти компонент на сцене |
| `RegisterComponentOnNewGameObject<T>(Lifetime, name)` | Создать новый GameObject с компонентом; `.UnderTransform(t)` — родитель |
| `RegisterEntryPoint<T>()` | Объект с жизненным циклом (см. ниже), создаётся сразу при построении контейнера |

Lifetime: `Singleton` (один на контейнер и дочерние), `Scoped` (один на scope), `Transient` (новый при каждом разрешении).

## Точки входа

Обычный C#-класс получает жизненный цикл без MonoBehaviour, если реализует интерфейсы и зарегистрирован через `RegisterEntryPoint`:

| Интерфейс | Когда вызывается (по исходникам 1.19.0) |
|---|---|
| `IInitializable` / `IPostInitializable` | Сразу при построении контейнера (в `Awake` scope) |
| `IStartable` / `IPostStartable` | PlayerLoop `Startup` / `PostStartup` — примерно как `MonoBehaviour.Start` |
| `IAsyncStartable` | `Startup`, асинхронно |
| `IFixedTickable` / `IPostFixedTickable` | `FixedUpdate` / после него |
| `ITickable` / `IPostTickable` | `Update` / после него |
| `ILateTickable` / `IPostLateTickable` | `LateUpdate` / после него |
| `IDisposable` | При уничтожении scope |

У `OnApplicationPause` / `OnApplicationFocus` интерфейсов нет. Для них в проекте есть `ApplicationEvents`: маленький MonoBehaviour, который превращает сообщение Unity в событие C# (`IApplicationEvents.Paused`).

## Внедрение

```csharp
public sealed class EcsGame : IStartable, ITickable, IDisposable
{
    [Inject]
    public EcsGame(SaveService saveService, ITimeService timeService,
        EcsUguiEmitter uguiEmitter, IApplicationEvents applicationEvents) { ... }
}
```

- Предпочтительно внедрение **через конструктор**. Также поддерживаются `[Inject]` на методе, поле и свойстве; для MonoBehaviour — только метод, поле или свойство.
- `InjectAttribute` наследует `PreserveAttribute`. Помеченный конструктор не будет вырезан при управляемой оптимизации кода (IL2CPP), поэтому в проекте конструкторы точек входа помечаются `[Inject]`.
- Для ускорения в IL2CPP у VContainer есть генератор кода (Source Generator). В проекте он не подключён: объектов немного, и они создаются один раз.

## Как это используется в проекте

```
GameLifetimeScope (объект GameLifetimeScope в Main.unity)
  ├── GameConfig             RegisterInstance(gameConfig)         — поле в инспекторе → Data/GameConfig.asset
  ├── SaveService            RegisterInstance(new SaveService())
  ├── ITimeService           Register<ITimeService, UnityTimeService>(Singleton)
  ├── EcsUguiEmitter         RegisterComponent(emitter)          — поле в инспекторе
  ├── IBusinessViewFactory   RegisterInstance(new BusinessViewFactory(businessPrefab, businessContainer))
  ├── IApplicationEvents     RegisterComponentOnNewGameObject<ApplicationEvents>(...).UnderTransform(transform)
  ├── EcsGame                RegisterEntryPoint                  — IStartable, ITickable, IDisposable
  └── FrameAllocationMonitor RegisterEntryPoint                  — только #if DEVELOPMENT_BUILD && !UNITY_EDITOR
```

- `EcsGame.Start` строит мир, добавляет системы (`GameSystems.AddGameSystems`) и передаёт сервисы в ECS: `systems.Inject(_saveService, _timeService)`.
- `EcsGame.Tick` вызывает `systems.Run()`, `EcsGame.Dispose` — финальное сохранение и уничтожение мира.
- Системы про VContainer не знают, VContainer про системы тоже. Граница между ними проходит по `EcsGame`.
- `GameLifetimeScope.cs` — это бывший `EcsEntryPoint.cs` с тем же GUID скрипта, поэтому компонент в сцене и ссылка `emitter` сохранились при переходе.

## Подводные камни

- Если конструктор нельзя разрешить (например, параметр `string`), регистрируйте через `RegisterInstance` или фабрику. Так сделано с `SaveService(string directory = null)`.
- Код, который работает с наследником `LifetimeScope` (например, `FindAnyObjectByType<GameLifetimeScope>()` в тестах), требует ссылку на сборку `VContainer` в своём asmdef.
- Уничтожение объекта scope вызывает `Dispose` у точек входа. PlayMode-тест пользуется этим, чтобы получить финальное сохранение до восстановления настоящего сейва.
