# Пакеты и API Unity

Версия редактора: **Unity 6 (`6000.5.0f1`)**. Список пакетов — `Packages/manifest.json`.

Многие пакеты достались от шаблона 2D URP и игрой не используются (`2d.animation`, `aseprite`, `psdimporter`, `spriteshape`, `tilemap`, `timeline`, `visualscripting`, `multiplayer.center`, `collab-proxy`). Их можно удалить, чтобы ускорить импорт и упростить зависимости.

---

## uGUI (`com.unity.ugui` 2.5.0)

Документация: https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/index.html

- UI строится из `Canvas` → `RectTransform`-иерархия → компоненты `Button`, `Slider`, `Image`, Layout Groups.
- **`Button.onClick`** — `UnityEvent`. `AddListener(lambda)` создаёт замыкание; снимать через `RemoveAllListeners()` / `RemoveListener` при уничтожении.
- **`Selectable.interactable`** — блокировка кнопки (так в проекте отключаются купленные апгрейды).
- **`Slider.value`** — значение 0..1 при min = 0, max = 1 (прогресс уровня).
- **Производительность:** любое изменение элемента помечает Canvas «грязным» и вызывает перестроение мешей всего Canvas. Часто меняющиеся элементы (счётчик денег) выносите в **отдельный вложенный Canvas**. Отключайте `Raycast Target` у неинтерактивных Image/Text.
- Для ввода через uGUI в сцене нужен `EventSystem` (с `InputSystemUIInputModule` при новой системе ввода).

## TextMeshPro (входит в uGUI в Unity 6)

Документация: https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/TextMeshPro/index.html

- В проекте используется `TextMeshProUGUI` (`using TMPro;`) для текстов UI.
- Присваивание `text` строкой, собранной через интерполяцию, каждый кадр создаёт мусор для GC. Для счётчиков:
  - обновлять текст только при изменении отображаемого значения;
  - или использовать `SetText("Money: {0:1}", value)` — форматирование без аллокации строки (поддерживает ограниченный формат `{index:decimals}`).
- Шрифтовые ассеты (SDF) лежат в `Assets/TextMesh Pro`. Для кириллицы нужен свой Font Asset с нужным набором символов.

## Universal Render Pipeline (`com.unity.render-pipelines.universal` 17.5.0)

Документация: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/index.html

- Проект на 2D Renderer. Для чисто UI-игры важны: отключённый HDR и пост-обработка на мобильных, отсутствие лишних камер.
- Если UI в режиме `Screen Space - Overlay`, URP-настройки его почти не затрагивают.

## Input System (`com.unity.inputsystem` 1.19.0)

Документация: https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/index.html

- В `ProjectSettings` выбран `activeInputHandler: 1` — **только новая система ввода**. Старый `UnityEngine.Input` бросит исключение.
- Для uGUI в `EventSystem` должен стоять `InputSystemUIInputModule`.
- Пригодится для «клика» по экрану (Roadmap, этап 3) — через `InputAction` или `Touchscreen.current` / `Pointer.current`.

## Unity Test Framework (`com.unity.test-framework` 1.7.0)

Документация: https://docs.unity3d.com/Packages/com.unity.test-framework@1.7/manual/index.html

- Основан на NUnit. Окно: **Window → General → Test Runner**.
- **EditMode-тесты** — без запуска сцены, быстрые; подходят для систем ECS и сервисов. **PlayMode-тесты** — `[UnityTest]` с `IEnumerator`, для проверки сцены.
- Тестам нужна отдельная asmdef с ссылками на `UnityEngine.TestRunner`, `UnityEditor.TestRunner`, `nunit.framework.dll` и на runtime-сборку игры. Поэтому сначала нужно завести asmdef для кода игры (Roadmap, этап 1).
- Пример теста системы:

```csharp
[Test]
public void Run_EnoughMoney_LevelIncreased()
{
    var world = new EcsWorld();
    var systems = new EcsSystems(world);
    systems.Add(new LevelUpBusinessSystem()).Inject().Init();

    // Arrange: банк + бизнес с событием LevelUpBusinessEvent
    // Act: systems.Run();
    // Assert: уровень +1, баланс уменьшился на цену

    systems.Destroy();
    world.Destroy();
}
```

Сейчас компоненты содержат ссылки на `MoneyView`/`BusinessView`. В тестах они будут `null`, и системы упадут. Это ещё одна причина отвязать View от логики (Roadmap, этап 2).
- **Проверка аллокаций:** `Assert.That(() => systems.Run(), Is.Not.AllocatingGCMemory())` — нужны `using UnityEngine.TestTools.Constraints;` и `using Is = UnityEngine.TestTools.Constraints.Is;`. Констрейнт считает сэмплы профайлера `GC.Alloc` на текущем потоке. `GC.GetAllocatedBytesForCurrentThread()` в Mono от Unity для этого не подходит: возвращает 0.
- Запуск из CLI (для CI): `Unity -batchmode -runTests -testPlatform EditMode -testResults results.xml -projectPath .`

## ProfilerRecorder (`Unity.Profiling`)

Документация: https://docs.unity3d.com/ScriptReference/Unity.Profiling.ProfilerRecorder.html

- Читает счётчики профайлера из кода, без подключённого Profiler: `ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame")`, значение прошлого кадра — `LastValue`. Не забыть `Dispose()`.
- В проекте используется в `FrameAllocationMonitor` (только Development-сборка).
- В редакторе счётчик включает аллокации самого редактора, поэтому надёжные цифры получаются только в сборке. Кроме того, `TMP_Text.SetText` выделяет память только в редакторе (`#if UNITY_EDITOR`).

## ScriptableObject

Документация: https://docs.unity3d.com/Manual/class-ScriptableObject.html

- `BusinessDataContainer` — конфиг бизнеса, создаётся через `[CreateAssetMenu]`: **Create → Scriptable Objects → Business Data Container**.
- Свойства `[field: SerializeField] public X Prop { get; private set; }` — сериализуются и доступны только на чтение снаружи.
- Важно: в редакторе изменения SO в Play Mode **сохраняются в ассет**. Не записывайте в конфиги рантайм-состояние.

## JsonUtility

Документация: https://docs.unity3d.com/ScriptReference/JsonUtility.html

- Используется в `SaveService`. Сериализует публичные поля и `[SerializeField]` классов/struct с `[Serializable]`.
- **Не поддерживает:** словари, свойства, полиморфизм, `DateTime` (поэтому время хранится строкой ISO-8601), корневые массивы.
- Для словарей по ID бизнесов (Roadmap, этап 0) понадобится либо массив пар `{ id, data }`, либо **Newtonsoft Json** (`com.unity.nuget.newtonsoft-json`).

## Application.persistentDataPath и жизненный цикл

- `persistentDataPath` — папка для сохранений, своя на каждой платформе (macOS: `~/Library/Application Support/<company>/<product>`).
- `OnApplicationPause(true)` — приложение свернули (основной момент сохранения на мобильных).
- `OnApplicationQuit` / `OnDestroy` — выход на десктопе и в редакторе. На мобильных могут не вызваться.
- WebGL: файловая система — IndexedDB. Запись асинхронно синхронизируется, при закрытии вкладки события могут не прийти — нужно автосохранение по таймеру.
