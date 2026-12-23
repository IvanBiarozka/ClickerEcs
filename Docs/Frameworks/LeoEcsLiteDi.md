# LeoECS Lite DI (ecslite-di)

- **Репозиторий:** https://github.com/Leopotam/ecslite-di
- **Пакет:** `"com.leopotam.ecslite.di": "https://github.com/Leopotam/ecslite-di.git#482b14e87c09cd1bf3f8f3dffc5c0099f00a693a"` (закреплён по коммиту)
- **Namespace:** `Leopotam.EcsLite.Di`

> ⚠️ **Статус:** разработка прекращена, репозиторий архивирован (с 22.04.2026). Пакет стабилен. Версия закреплена по хешу коммита, решение остаться на LeoECS — в [LeoEcsLite.md](LeoEcsLite.md).

Расширение автоматически заполняет поля систем: мирами, пулами, фильтрами, shared-данными и произвольными объектами. Ручной код `Init` с `GetPool`/`Filter` больше не нужен.

## Подключение

```csharp
_systems
    .Add(new System1())
    .AddWorld(new EcsWorld(), "events")
    // Inject() — ПОСЛЕ регистрации всех систем и миров, но ДО Init()
    .Inject(/* custom-объекты */)
    .Init();
```

## Типы полей

Все поля объявляются `readonly` с инициализатором `= default` (мир по умолчанию) или `= "имяМира"`. Значение берётся через `.Value`.

### EcsWorldInject

```csharp
readonly EcsWorldInject _world = default;
readonly EcsWorldInject _eventsWorld = "events";
// _world.Value.NewEntity();
```

### EcsPoolInject<T>

```csharp
readonly EcsPoolInject<Health> _healthPool = default;
// ref Health h = ref _healthPool.Value.Get(entity);
// Быстро создать сущность с одним компонентом (удобно для событий):
// ref var evt = ref _eventPool.NewEntity(out int entity);
```

### EcsFilterInject<Inc<...>, Exc<...>>

```csharp
readonly EcsFilterInject<Inc<C1>> _f1 = default;
readonly EcsFilterInject<Inc<C1, C2>> _f2 = default;
readonly EcsFilterInject<Inc<C1>, Exc<C2>> _f3 = default;

// foreach (int e in _f2.Value) { ... }
// пулы компонентов фильтра без отдельного EcsPoolInject:
// EcsPool<C1> pool = _f2.Pools.Inc1;
```

- `Inc<>` — до 8 типов, `Exc<>` — до 4. Если нужно больше, объявите свою структуру, реализующую `IEcsInclude` / `IEcsExclude`.

### EcsSharedInject<T>

```csharp
readonly EcsSharedInject<SharedData> _shared = default; // то же, что systems.GetShared<SharedData>()
```

### EcsCustomInject<T>

```csharp
_systems.Add(new SaveGameSystem()).Inject(new SaveService()).Init();

class SaveGameSystem : IEcsRunSystem
{
    readonly EcsCustomInject<SaveService> _saveService = default;
    // _saveService.Value.Save(...)
}
```

Поле получает объект из `Inject(...)` совместимого типа. Сюда же можно передавать интерфейсы сервисов (`ITimeService`) — так системы удобнее подменять в тестах.

## Как это используется в проекте

- `EcsGame.Start()` → `_systems.Inject(_saveService, _timeService)`. Сами объекты создаёт VContainer (`GameLifetimeScope`) и передаёт в конструктор `EcsGame`; см. [VContainer.md](VContainer.md).
- Системы используют `EcsFilterInject`, `EcsPoolInject`, `EcsCustomInject<SaveService>` и `EcsCustomInject<ITimeService>` (интерфейс тоже подходит: поле получает объект совместимого типа).
- Порядок в `EcsGame.Start()`: `ConvertScene → AddGameSystems → Inject → InjectUgui → Init` — соответствует требованию «Inject после всех Add и до Init».

## Советы

- Пул компонента, который уже есть в `Inc` фильтра, можно брать через `_filter.Pools.Inc1` и не объявлять отдельный `EcsPoolInject`.
- В тестах создавайте `EcsSystems`, добавляйте тестируемую систему, вызывайте `Inject(fakeService)` и `Init()` — DI работает так же, как в игре.
