# UniLeo-Lite

- **Репозиторий:** https://github.com/voody2506/UniLeo-Lite
- **Пакет:** `"com.voody.unileo.lite": "https://github.com/voody2506/UniLeo-Lite.git"`
- **Namespace:** `Voody.UniLeo.Lite`
- **Лицензия:** в README не указана — проверить перед публикацией коммерческой сборки.

Конвертирует GameObject из сцены (и созданные в рантайме префабы) в ECS-сущности. Начальные значения компонентов задаются в инспекторе.

> ⚠️ README требует **форк ядра** `"com.leopotam.ecslite": "https://github.com/voody2506/ecslite.git"`, а в проекте подключён оригинальный `Leopotam/ecslite`. Сейчас всё работает, но при обновлении пакетов возможна несовместимость — помнить об этом и закрепить версии обоих пакетов.

## Компонент и провайдер

```csharp
[Serializable] // обязательно, иначе поля не видны в инспекторе
public struct BankComponent
{
    public float bankBalance;
    public MoneyView moneyView;
}

[DisallowMultipleComponent]
public sealed class BankComponentProvider : MonoProvider<BankComponent> { }
```

Провайдер вешается на GameObject, значения задаются в инспекторе. Ограничение: **после конвертации правки в инспекторе не попадают в компонент.**

## ConvertToEntity

Компонент на GameObject (обычно добавляется вместе с провайдерами), режимы:

| Режим | Поведение |
|---|---|
| **Convert And Inject** | Создаёт сущность с компонентами из всех провайдеров на объекте; GameObject остаётся. |
| **Convert And Destroy** | После конвертации уничтожает GameObject. |
| **Convert And Save** | Сохраняет id сущности в `ConvertToEntity`; получить можно через `TryGetEntity()` (возвращает nullable). |

Также в инспекторе можно указать мир, в который конвертировать (если используются именованные миры).

## Как устроено внутри (по исходникам пакета)

- В пакете нет своей asmdef: файл `Leopotam.Ecs.asmref` ссылается на GUID asmdef `Leopotam.EcsLite`, и код UniLeo компилируется внутрь этой сборки. Поэтому в наших asmdef достаточно ссылки на `Leopotam.EcsLite`.
- `ConvertScene()` просто добавляет в `EcsSystems` систему `WorldInitSystem`.
- `WorldInitSystem.PreInit` находит все `ConvertToEntity` через `GameObject.FindObjectsOfType`, создаёт сущности и вызывает `Convert` у каждого провайдера. **После конвертации провайдеры уничтожаются** (`Destroy(component)`).
- **Порядок `FindObjectsOfType` Unity не гарантирует** → порядок сущностей в фильтрах не обязан совпадать с порядком в иерархии.
- Объекты, созданные позже (`Instantiate`), в `Start` у `ConvertToEntity` создают сущность-заявку с `InstantiateComponent`. `WorldInitSystem.Run` конвертирует их на следующем кадре.

## ConvertScene

```csharp
_systems = new EcsSystems(_world);
_systems
    .ConvertScene()   // найти все объекты с провайдерами и создать сущности
    .Add(new ExampleSystem())
    .Init();
```

- Если подключён `ecslite-unityeditor`, `ConvertScene()` ставится **после** `EcsWorldDebugSystem`.
- Префабы, созданные в рантайме через `Instantiate`, по README конвертируются автоматически. Механизм в README не описан — проверить на практике перед генерацией UI из конфигов (Roadmap, этап 4).

## Как это используется в проекте

- `EcsEntryPoint.Start()` вызывает `_systems.ConvertScene()` до добавления систем.
- `BankComponentProvider` — на объекте денег; `RevenueComponentProvider` — на каждом префабе бизнеса. Ссылки на `BusinessDataContainer` и `BusinessView` задаются в инспекторе.
- **Порядок сущностей в фильтре = порядок `FindObjectsOfType`, не порядок иерархии.** Поэтому сохранения сопоставляются по `BusinessDataContainer.Id`, а не по порядку.
