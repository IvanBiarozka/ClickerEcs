# LeoECS Lite uGUI (ecslite-unity-ugui)

- **Репозиторий:** https://github.com/Leopotam/ecslite-unity-ugui
- **Пакет:** `"com.leopotam.ecslite.unity.ugui": "https://github.com/Leopotam/ecslite-unity-ugui.git#683a92a608a10170daec6b0f0f7076c8b0b0a3e5"` (закреплён по коммиту; требует установленный ecslite)
- **Namespace:** `Leopotam.EcsLite.Unity.Ugui`

> ⚠️ **Статус:** разработка прекращена, репозиторий архивирован (с 22.04.2026).

Расширение превращает события uGUI (клик, drag, ввод и т. д.) в ECS-события, чтобы ввод обрабатывался системами, а не лямбдами в MonoBehaviour.

## Как устроено

1. **`EcsUguiEmitter`** (MonoBehaviour) вешается на корневой Canvas / корень UI и передаётся в код через инспектор.
2. **Action-компоненты** (`EcsUguiClickAction` и аналоги) вешаются на виджеты. Они слушают события uGUI, ищут вверх по иерархии `EcsUguiEmitter` и создают ECS-события. У action в инспекторе задаётся **имя виджета** — по нему потом фильтруются события и внедряются ссылки.
3. События — обычные ECS-компоненты (`EcsUguiClickEvent` и т. д.) с полем `Sender`.

## Подключение

```csharp
[SerializeField] EcsUguiEmitter _uguiEmitter;

_systems
    .Add(new Test1System())
    .Add(new Test2System())
    // ПОСЛЕ всех систем, зависящих от событий uGUI, и до Init()
    .InjectUgui(_uguiEmitter)
    .Init();
```

Пример очистки из README показывает, что расширение использует отдельный мир `"ugui-events"`:

```csharp
_systems.GetWorld("ugui-events").Destroy();
_systems.Destroy();
_systems.GetWorld().Destroy();
```

## Получение ссылок на виджеты

```csharp
// через атрибут — поля заполнены к моменту Init()
[EcsUguiNamed("MyButton")] Button _btn;
[EcsUguiNamed("MyButton")] GameObject _btnGo;

// или через emitter
readonly EcsCustomInject<EcsUguiEmitter> _ugui = default;
Button btn = _ugui.Value.GetNamedObject("MyButton").GetComponent<Button>();
```

## Обработка событий

**Вариант 1 — callback-система:**

```csharp
public class MenuClickSystem : EcsUguiCallbackSystem
{
    [Preserve] // чтобы IL2CPP не вырезал метод
    [EcsUguiClickEvent("exit-button")]
    void OnExitClicked(in EcsUguiClickEvent evt) { /* ... */ }

    [Preserve]
    [EcsUguiClickEvent] // любой клик
    void OnAnyClick(in EcsUguiClickEvent evt) { }
}
```

Доступные атрибуты: `EcsUguiClickEvent`, `EcsUguiUpEvent`, `EcsUguiDownEvent`, `EcsUguiDragStartEvent`, `EcsUguiDragMoveEvent`, `EcsUguiDragEndEvent`, `EcsUguiEnterEvent`, `EcsUguiExitEvent`, `EcsUguiScrollViewEvent`, `EcsUguiSliderChangeEvent`, `EcsUguiTmpDropdownChangeEvent`, `EcsUguiTmpInputChangeEvent`, `EcsUguiTmpInputEndEvent`, `EcsUguiDropEvent`.

**Вариант 2 — фильтр по компоненту-событию:**

```csharp
foreach (int e in _clickEvents)
{
    ref EcsUguiClickEvent data = ref _clickEventsPool.Get(e);
    // data.Sender — GameObject источника
}
```

README не описывает, как и когда события удаляются. Перед использованием второго варианта проверьте это по исходникам пакета (`Library/PackageCache`).

## Как это используется в проекте

- `EcsUguiEmitter` сериализован в `GameLifetimeScope`, регистрируется в VContainer и приходит в `EcsGame`; там `InjectUgui(emitter)` вызывается перед `Init()`.
- **Сейчас события uGUI не используются:** кнопки бизнесов подписываются лямбдами `AddListener` в `BusinessInputSystem` — единственной системе, которая знает про кнопки.
- Roadmap, этап 2: перейти на `EcsUguiClickEvent`. Сложность — бизнесов несколько, и кнопки однотипные. Нужно сопоставить `Sender` с сущностью бизнеса (например, через `ConvertToEntity` в режиме Convert And Save / словарь `GameObject → EcsPackedEntity`). Альтернатива — оставить `AddListener`, но вынести его в отдельную input-систему.
