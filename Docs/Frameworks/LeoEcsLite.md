# LeoECS Lite

- **Репозиторий:** https://github.com/Leopotam/ecslite
- **Пакет:** `"com.leopotam.ecslite": "https://github.com/Leopotam/ecslite.git#d46f3b209ea163810823aeea7d2610d38ad6cdf8"` в `Packages/manifest.json` (закреплён по коммиту)
- **Лицензия:** MIT-Red
- **Требования:** C# 7.3+

> ⚠️ **Статус:** автор прекратил поддержку. Библиотека считается стабильной, но в качестве замены рекомендует **EcsProto** (https://gitverse.ru/leopotam/ecsproto).
>
> **Решение проекта:** остаёмся на LeoECS Lite. Он стабилен, известных багов нет, проект небольшой, а переход на EcsProto затронул бы все системы, тесты и UniLeo — без выигрыша для игры. Все пакеты LeoECS закреплены по хешу коммита, поэтому архивация репозиториев ничего не сломает. К вопросу вернуться, если понадобятся возможности EcsProto или пакеты перестанут скачиваться (тогда — встроить их в `Packages/`, как UniLeo).

## Основные понятия

| Понятие | Что это |
|---|---|
| **World** (`EcsWorld`) | Контейнер сущностей и пулов компонентов. Миры изолированы друг от друга. |
| **Entity** | Просто `int`. Не существует без компонентов: удаление последнего компонента удаляет сущность. |
| **Component** | `struct` с данными. Логики нет (максимум — простые хелперы). |
| **Pool** (`EcsPool<T>`) | Хранилище компонентов одного типа. Через него добавляют, читают, удаляют. |
| **Filter** (`EcsFilter`) | Набор сущностей, удовлетворяющих условиям `Inc`/`Exc`. Данные не хранит — только id. |
| **System** | Класс с логикой, реализующий интерфейсы жизненного цикла. |
| **EcsSystems** | Группа систем, вызывающая их по порядку добавления. |

## World

```csharp
EcsWorld world = new EcsWorld();
int entity = world.NewEntity();
world.DelEntity(entity);            // удаляет все компоненты, затем сущность
world.CopyEntity(src, dst);         // копирует компоненты
world.Destroy();                    // обязательно, когда мир больше не нужен
```

## Pool

```csharp
EcsPool<Health> pool = world.GetPool<Health>();

ref Health h = ref pool.Add(entity);   // DEBUG: исключение, если компонент уже есть
bool exists = pool.Has(entity);
ref Health h2 = ref pool.Get(entity);  // DEBUG: исключение, если компонента нет
pool.Del(entity);                      // без ошибки, если компонента нет; если он был последним — сущность удаляется
pool.Copy(src, dst);
```

- `Add`/`Get` возвращают `ref`. Работайте через `ref`, иначе изменится копия struct.
- Удалённые компоненты возвращаются в пул и при переиспользовании сбрасываются в `default`.

**В проекте:** повторный клик по кнопке до обработки события вызовет `Add` на уже существующем событии → исключение в DEBUG. Если это станет проблемой — проверять `Has` перед `Add`.

## Filter

```csharp
EcsFilter filter = world.Filter<Weapon>().Inc<Owner>().Exc<Broken>().End();

foreach (int entity in filter)
{
    ref Weapon weapon = ref weaponPool.Get(entity);
}
```

- Фильтр кешируется и обновляется автоматически, пересоздавать не нужно.
- Один и тот же компонент не может быть одновременно в `Inc` и `Exc`.
- `filter.GetEntitiesCount()` — количество сущностей.
- README не описывает правила изменения компонентов во время обхода фильтра. В проекте события удаляются (`Del`) прямо в `foreach` по фильтру этого же события. Это работает: LeoECS Lite блокирует фильтр на время обхода и применяет изменения после. Но поведение не задокументировано, так что для нового кода безопаснее не полагаться на конкретный порядок.

## Packed entity — хранение ссылок на сущности

`int`-сущность может быть удалена и переиспользована, поэтому долгоживущие ссылки хранят «упакованными»:

```csharp
EcsPackedEntity packed = world.PackEntity(entity);
if (packed.Unpack(world, out int alive)) { /* сущность ещё жива */ }

EcsPackedEntityWithWorld packedWw = world.PackEntityWithWorld(entity);
if (packedWw.Unpack(out EcsWorld w, out int alive2)) { }
```

## Системы

```csharp
class MySystem : IEcsPreInitSystem, IEcsInitSystem, IEcsRunSystem,
                 IEcsPostRunSystem, IEcsDestroySystem, IEcsPostDestroySystem
{
    public void PreInit(IEcsSystems systems) { }     // в Init(), до всех Init
    public void Init(IEcsSystems systems) { }        // в Init(), после всех PreInit
    public void Run(IEcsSystems systems) { }         // каждый Run()
    public void PostRun(IEcsSystems systems) { }     // в Run(), после всех Run
    public void Destroy(IEcsSystems systems) { }     // в Destroy(), до всех PostDestroy
    public void PostDestroy(IEcsSystems systems) { } // в Destroy(), после всех Destroy
}
```

Система реализует хотя бы один интерфейс. Порядок вызова — порядок `Add`.

```csharp
_world = new EcsWorld();
_systems = new EcsSystems(_world /*, sharedData */);
_systems
    .Add(new MySystem())
    .AddWorld(new EcsWorld(), "events")  // именованный мир (опционально)
    .Init();

void Update() => _systems?.Run();

void OnDestroy()
{
    _systems?.Destroy();   // сначала системы
    _world?.Destroy();     // потом мир
}
```

- `systems.GetWorld()` — мир по умолчанию, `systems.GetWorld("events")` — именованный.
- `new EcsSystems(world, shared)` + `systems.GetShared<T>()` — один общий объект для всех систем.
- Для `Update` и `FixedUpdate` делают две разные `EcsSystems` над одним миром.

## Кастомный сброс и копирование

```csharp
struct MyComponent : IEcsAutoReset<MyComponent>
{
    public List<int> Items;
    public void AutoReset(ref MyComponent c) { c.Items ??= new List<int>(); c.Items.Clear(); }
}
```

- `AutoReset` вызывается при создании и при возврате компонента в пул. Стандартная очистка при этом **отключается**: за утечки отвечаете вы.
- `IEcsAutoCopy<T>` аналогично переопределяет `Copy`.

## DEBUG и RELEASE

- Проверки и исключения работают только при define `DEBUG`: в Editor и Development Build. В релизной сборке они вырезаются. Тестировать нужно в DEBUG.
- `LEOECSLITE_WORLD_EVENTS` включает `IEcsWorldEventListener` (`OnEntityCreated/Changed/Destroyed`, …), `LEOECSLITE_FILTER_EVENTS` — `IEcsFilterEventListener` (`OnEntityAdded/Removed`). Автор не рекомендует их из-за производительности.

## Прочее

- Библиотека не потокобезопасна.
- Отладка в редакторе: расширение `ecslite-unityeditor` (`EcsWorldDebugSystem`) показывает сущности в иерархии. В проекте пока не подключено — рекомендуется добавить под `#if UNITY_EDITOR`.

## Как это используется в проекте

- Один мир по умолчанию, одна группа `EcsSystems` в `EcsGame` (точка входа VContainer).
- Компоненты: `RevenueComponent`, `BankComponent`, `LastSaveTimeComponent`.
- События-теги на сущностях бизнеса: `Add` по клику, `Del` в обрабатывающей системе.
- Пулы и фильтры не создаются вручную — их внедряет `ecslite-di` (см. [LeoEcsLiteDi.md](LeoEcsLiteDi.md)).
