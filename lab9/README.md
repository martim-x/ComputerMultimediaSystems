# Лабораторные 9 и 9а — Unity, тема 9 «Программирование генерации 3D-объектов» и тема 9а «Программирование обработки щелчков мышью»

Проект Unity: `lab9/`. Три сцены: `Assets/Scenes/кубики.unity` и `Assets/Scenes/Генерация объектов.unity`
(по `labs/lab9.pdf`), `Assets/Scenes/Щелчки мышью.unity` (по `labs/lab9a.pdf`). Все сцены, материалы и префабы
созданы кодом через Unity Editor API (`Assets/Editor/Lab9ProjectBuilder.cs`); сериализованный Unity YAML
вручную не писался.

## Как это сделано (кратко)

1. **Сцены, префабы и материалы строятся кодом.** `Assets/Editor/Lab9AssetFactory.cs` создаёт материалы
   и два префаба (`Sphere_Spawn`, `Cube_Click`), `Lab9SceneBuilder.cs` — три сцены: пустая сцена →
   `Plane` с `Rigidbody` (гравитация выключена, `Is Kinematic` включён) → скрипт `SpawnCubes` →
   камера, свет, подсказка → сохранение `.unity`. Руками в сцене ничего не расставлялось.
2. **Генерация объектов — один скрипт на плоскость.** `SpawnCubes.Update()` слушает клавиши:
   `Q` → `GameObject.CreatePrimitive(Cube)` + `Rigidbody` в случайной точке в границах плоскости
   (позиция считается из `localScale` плоскости, поэтому всегда внутри), `Space` →
   `Instantiate(prefab1, позиция, поворот)`, `W` → плавный наклон плоскости вокруг Z на 40°.
   Рождённым кубам выдаётся материал `M_Cube`, сферы приходят из префаба.
3. **Щелчки мышью** — `ClickHandler` реализует `IPointerClickHandler`: в `OnPointerClick` берёт
   `eventData.pointerPressRaycast.worldPosition`, считает `distance = (target − камера).normalized`,
   красит объект в случайный RGB и бьёт `AddForceAtPosition(distance * force, target)`. На камере —
   `PhysicsRaycaster`, на сцене — `EventSystem` со `StandaloneInputModule`, иначе клики не доходят.
4. **Стенка 4 × 8** — 32 клона префаба `Cube_Click` (`PrefabUtility.InstantiatePrefab`), поэтому у всех
   одинаковые коллайдер, Rigidbody и скрипт: щёлкать можно по любому кубу.
5. **Чистая математика вынесена отдельно** — `SpawnMath` (точки в границах, вектор силы, поворот наклона),
   чтобы её можно было проверять числами без запуска игры.
6. **Меню и проверки.** `Lab9ProjectBuilder` — меню **Lab9** (собрать сцены, проверить проект, открыть
   сцену) и batch-точки `BuildAllBatch` / `ValidateBatch`; `Lab9Validation` — 68 проверок: состав сцен,
   назначенные ссылки, стенка ровно 32 куба, 3000/50000 точек генерации внутри границ, формула удара,
   реальный вызов `OnPointerClick`, физический прогон падения и сваливания.

## Версии и окружение

| Компонент | Значение |
|---|---|
| Unity Editor | `6000.5.10f1` (revision `3bd4f66ad299`), Apple Silicon |
| Шаблон проекта | `com.unity.template.urp-blank` (URP 17.5.0) |
| Render pipeline | Universal Render Pipeline, `Assets/Settings/PC_RPAsset.asset` |
| Ввод | `activeInputHandler = 2` (Both: Input Manager + Input System) — legacy `Input.GetKey` работает |
| Лицензия | Unity Personal, активирована |

## Как открыть и запустить

1. Открыть папку `lab9/` в Unity Hub редактором `6000.5.10f1`.
2. Сцена «кубики»: **Q** — родить куб над плоскостью в случайной точке её границ (куб с Rigidbody падает
   на плоскость), **W** — наклонить плоскость вокруг оси Z на 40°, кубики съезжают в сторону −X и сваливаются.
3. Сцена «Генерация объектов»: то же плюс **Space** — сфера из префаба `prefab1` методом
   `Instantiate(prefab1, позиция, поворот)`; кубы и сферы падают на плоскость, **W** сбрасывает их наклоном.
4. Сцена «Щелчки мышью»: щелчок мышью по кубу меняет его цвет на случайный RGB и бьёт Rigidbody
   в точке щелчка (`AddForceAtPosition`) — стенка 8 × 4 из клонов префаба постепенно разрушается.
5. Меню **Lab9 → Собрать сцены** пересобирает все ассеты и три сцены с нуля; **Lab9 → Проверить проект**
   запускает 68 проверок и печатает `[LAB9][PASS]` / `[LAB9][FAIL]` в Console.

Все три сцены включены в Build Settings (индексы 0–2, все включены).

## Что создано

- `Assets/Scenes/кубики.unity` — `Plane` (Rigidbody: useGravity = false, isKinematic = true, скрипт
  `SpawnCubes`), `Main Camera` (тег MainCamera), `Sun`, подсказка по клавишам.
- `Assets/Scenes/Генерация объектов.unity` — та же плоскость со скриптом `SpawnCubes`, у которого
  поле `prefab1` ссылается на префаб сферы, а `cubeMaterial` — на `M_Cube`; самой сферы на сцене нет.
- `Assets/Scenes/Щелчки мышью.unity` — `EventSystem` (EventSystem + StandaloneInputModule), `Plane`
  под кубами, `Cube` (Rigidbody + ClickHandler, поднят на 0.5 — половину высоты), группа `Wall` из
  32 клонов префаба (8 в ширину × 4 в высоту), `Main Camera` с компонентой `PhysicsRaycaster`, `Sun`.
- `Assets/Scripts/` — `SpawnCubes` (генерация кубов по Q, сфер по Space, наклон по W),
  `ClickHandler` (`IPointerClickHandler`: случайный RGB + удар `AddForceAtPosition`),
  `SpawnMath` (чистая математика: точки в границах плоскости, вектор силы удара, поворот наклона —
  для численных проверок); сборки `Lab9.Runtime.asmdef` → `Lab9.Editor.asmdef`.
- `Assets/Editor/` — `Lab9ProjectBuilder` (меню Lab9 + batch-точки входа), `Lab9AssetFactory`
  (URP-материалы, префабы сферы и куба), `Lab9SceneBuilder` (три сцены), `Lab9Validation` (автопроверка).
- `Assets/Prefabs/Sphere_Spawn.prefab` — сфера с Rigidbody (остальные параметры по умолчанию) и SphereCollider.
- `Assets/Prefabs/Cube_Click.prefab` — куб с BoxCollider, Rigidbody и скриптом `ClickHandler` (force = 100).
- `Assets/Materials/` — `M_Plane`, `M_Cube`, `M_Sphere` (шейдер Universal Render Pipeline/Lit).

## Карта пунктов `labs/lab9.pdf` (1–13)

| № | Требование | Где в проекте | Как проверить | Статус |
|---|---|---|---|---|
| 1 | Новая сцена + Plane | Сцена «кубики», объект `Plane` | `[LAB9][PASS] cubes \| Plane exists with collider` | ✓ |
| 2 | Rigidbody плоскости: убрать гравитацию, Is Kinematic | `Plane`: Rigidbody useGravity = false, isKinematic = true | `[LAB9][PASS] cubes \| Plane Rigidbody useGravity = false` и `isKinematic = true` | ✓ |
| 3 | Скрипт на Plane: по Q рождение куба над плоскостью в границах плоскости с Rigidbody | `SpawnCubes.Update` → `KeyCode.Q` → `SpawnCube()` (`CreatePrimitive` + `Rigidbody`, позиция `NextSpawnPosition()` из `HalfExtents`) | `[LAB9][PASS] cubes \| Plane has SpawnCubes script`; численно: 3000/3000 и 50000/50000 точек внутри границ; физически: куб с высоты 6 падает на плоскость (y → 0.50, v = 0) | ✓ |
| 4 | Десятки кубов, часть «сваливается» | Случайные точки по всей плоскости 10 × 10, край свободен | Численные проверки границ + физический прогон: куб останавливается на плоскости; при наклоне уходит за край | ✓ |
| 5 | W — наклон вокруг оси Z, сброс горки кубиков | `SpawnCubes`: `KeyCode.W` → наклон к 40° вокруг Z (`SpawnMath.TiltedRotation`), скорость 90°/с | Физический прогон: `Tilted plane: cube slides toward −X` (dx = −23.46) и `cube falls off the plane` (y 1.75 → −232.48) | ✓ |
| 6 | Сохранить сцену «кубики» | `Assets/Scenes/кубики.unity` | `[LAB9][PASS] assets \| Scene «кубики»` + `Scene saved on disk` | ✓ |
| 7 | Sphere + Rigidbody по умолчанию | `Sphere_Spawn.prefab` | `[LAB9][PASS] assets \| Sphere prefab has Rigidbody` (useGravity=True) | ✓ |
| 8 | Перетащить Sphere из Hierarchy в Project — префаб | `Assets/Prefabs/Sphere_Spawn.prefab` через `PrefabUtility.SaveAsPrefabAsset` | `[LAB9][PASS] assets \| Sphere prefab exists` | ✓ |
| 9 | Удалить Sphere со сцены — рождается только программно | На сцене «Генерация объектов» сферы нет | `[LAB9][PASS] spawn \| Sphere absent from scene (only prefab)` | ✓ |
| 10 | `public GameObject prefab1`; по Space `Instantiate(prefab1, позиция, поворот)` | `SpawnCubes.prefab1` + `SpawnFromPrefab()`; в сцене поле ссылается на `Sphere_Spawn` | `[LAB9][PASS] spawn \| prefab1 assigned to Sphere prefab` | ✓ |
| 11 | Space — шарики падают на плоскость | Тот же `NextSpawnPosition()` (границы плоскости), сфера с Rigidbody | Численные проверки границ точек рождения | ✓ |
| 12 | Кубики и сферы поочерёдно, наклон W сбрасывает всё | Один скрипт обрабатывает Q/Space/W | Проверки пунктов 3 и 5 | ✓ |
| 13 | Сохранить сцену «Генерация объектов» | `Assets/Scenes/Генерация объектов.unity` | `[LAB9][PASS] assets \| Scene «Генерация объектов»` + `Scene saved on disk` | ✓ |

## Карта пунктов `labs/lab9a.pdf` (1–18)

| № | Требование | Где в проекте | Как проверить | Статус |
|---|---|---|---|---|
| 1 | Event System (Create/UI/Event System) | Объект `EventSystem` (EventSystem + StandaloneInputModule) | `[LAB9][PASS] clicks \| EventSystem object present` + `has StandaloneInputModule` | ✓ |
| 2 | Cube + Script | `Cube` (экземпляр префаба) со скриптом `ClickHandler` | `[LAB9][PASS] clicks \| Cube exists with Rigidbody + ClickHandler` | ✓ |
| 3 | `using UnityEngine.EventSystems;` | `Assets/Scripts/ClickHandler.cs` | Компиляция 0 ошибок (`error CS`: 0) | ✓ |
| 4 | Наследование `MonoBehaviour, IPointerClickHandler` | `public class ClickHandler : MonoBehaviour, IPointerClickHandler` | Компиляция + реальный вызов интерфейсного метода валидатором | ✓ |
| 5 | `public void OnPointerClick(PointerEventData eventData)` | `ClickHandler.OnPointerClick` | Реальный вызов в валидаторе без исключений | ✓ |
| 6 | Случайный цвет RGB при каждом щелчке | `Random.Range` × 3 → `new Color` → `material.color` | `[LAB9][PASS] click \| Click changes color to random RGB` (before → after) | ✓ |
| 7 | Запуск Play и проверка | — | Play-сессия не записывалась (см. ограничения); код выполнен реальным вызовом | ✓ (адаптировано) |
| 8 | (*факультативно*) Rigidbody на Cube + Plane-опора, куб поднят на полвысоты | `Cube_Click.prefab` с Rigidbody; `Plane` в сцене; куб y = 0.5 | `[LAB9][PASS] clicks \| Plane under cubes present` + `Cube lifted half height above plane (y=0.50)` | ✓ |
| 9 | Physics Raycaster на Main Camera | `Main Camera` + `PhysicsRaycaster` | `[LAB9][PASS] clicks \| Main Camera has PhysicsRaycaster` | ✓ |
| 10 | `target = eventData.pointerPressRaycast.worldPosition`; `collid = Camera.main.transform.position` | `ClickHandler.OnPointerClick` | Компиляция + численная проверка формулы (см. № 12) | ✓ |
| 11 | Целая переменная силы, 100 | `public int force = 100` | `[LAB9][PASS] clicks \| Cube force = 100` | ✓ |
| 12 | `distance = (target − collid).normalized` | `ClickHandler` / `SpawnMath.HitForce` | `[LAB9][PASS] hitmath \| Formula matches PDF (target − collid).normalized * force` | ✓ |
| 13 | `collid = distance * force` | там же | `[LAB9][PASS] hitmath \| Hit force magnitude = force` (\|F\| = 100; 250 → 250) | ✓ |
| 14 | `AddForceAtPosition(collid, target)` | там же | Вызов выполнен в реальном `OnPointerClick` без исключений | ✓ |
| 15 | Запуск и проверка удара | — | Проверено вызовом + физическим прогоном (падение/сваливание Rigidbody) | ✓ (адаптировано) |
| 16 | Prefab для Cube | `Assets/Prefabs/Cube_Click.prefab` | `[LAB9][PASS] assets \| Cube prefab exists` (+BoxCollider, Rigidbody, ClickHandler) | ✓ |
| 17 | Клонирование куба перетаскиванием префаба | 32 экземпляра через `PrefabUtility.InstantiatePrefab` | `[LAB9][PASS] clicks \| Wall cubes are clones of the Cube prefab`; щелчок по клону меняет цвет и бьёт Rigidbody | ✓ |
| 18 | Стенка 4 × 8 (4 в высоту, 8 в ширину) клонов | Группа `Wall`: 8 × 4 = 32 | `[LAB9][PASS] clicks \| Wall has exactly 32 cubes` + `Wall layout 8 wide × 4 high` + `Scene saved on disk` | ✓ |

Дополнительно проверено: `activeInputHandler = 2` (Both — legacy `Input.GetKey` работает),
все три сцены в Build Settings и включены, назначенные ссылки `prefab1` / `EventSystem` /
`PhysicsRaycaster`, URP-материалы, численная логика генерации в границах плоскости
(3000/3000 + 50000/50000 точек) и направление силы удара (от камеры в точку щелчка).

## Результаты фактических проверок

Unity Editor `6000.5.10f1`, batchmode:

```bash
/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab9 \
  -executeMethod Lab9.EditorTools.Lab9ProjectBuilder.BuildAllBatch -logFile build.log
# EXIT=0, [Lab9][BUILD] OK, ошибок компиляции (error CS): 0

/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab9 \
  -executeMethod Lab9.EditorTools.Lab9ProjectBuilder.ValidateBatch -logFile validate.log
# EXIT=0, [LAB9][SUMMARY] passed=68 failed=0 total=68
```

Ключевые строки логов:

| Проверка | Результат |
|---|---|
| Компиляция C# | 0 ошибок |
| Сборка | `[Lab9] Сборка завершена: Assets/Scenes/кубики.unity, Assets/Scenes/Генерация объектов.unity, Assets/Scenes/Щелчки мышью.unity` → `[Lab9][BUILD] OK`, EXIT=0 |
| Валидация | `[LAB9][SUMMARY] passed=68 failed=0 total=68`, EXIT=0 |
| Сцена «кубики» | Plane + Rigidbody (useGravity=False, isKinematic=True) + SpawnCubes; tiltAngle=40, spawnHeight=6 |
| Сцена «Генерация объектов» | prefab1 → Sphere_Spawn; живой сферы на сцене нет |
| Сцена «Щелчки мышью» | EventSystem + StandaloneInputModule; Cube (y=0.50, force=100, ссылка на префаб); Main Camera + PhysicsRaycaster; стенка ровно 32 клона (8 × 4) |
| Генерация в границах плоскости (численно) | 3000/3000 точек `NextSpawnPosition()` внутри границ; 50000/50000 семплов `SpawnMath.RandomLocalPoint`; края (±5) принимаются, 5.01 — отклоняется |
| Сила удара (численно) | `(0,−5,10)`-направление → \|F\|=100; удар от камеры (+Z при камере с −Z, −X при камере справа); формула PDF сходится до 1e-4 |
| Реальный щелчок | `OnPointerClick` выполняется без исключений; цвет меняется RGBA(0.780, 0.300, 0.200) → RGBA(0.564, 0.438, 0.564); то же для клона стенки |
| Физика Q | куб с высоты 6 падает на плоскость: drop = 5.50, покой y = 0.50, v = (0, 0, 0) |
| Физика W | наклон 40°: кубик съезжает в −X (dx = −23.46) и сваливается (y 1.75 → −232.48) |
| Режим симуляции физики | после прогонов возвращён в автоматический (`m_SimulationMode: 0`), валидатор контролирует |

## Известные ограничения

- Интерактивная Play-сессия (щелчки мышью, зажатые клавиши) не записывалась; корректность `OnPointerClick`
  подтверждена реальным вызовом метода с подставленным `PointerEventData` в открытом валидаторе сценарии,
  а корректность генерации и наклона — физическим прогоном `Physics.Simulate`.
- Наклон плоскости по W плавный (90°/с) до фиксированных 40°: угол в PDF не задан; 40° выбран так,
  чтобы кубики гарантированно съезжали при стандартном трении (tan 40° > статического трения 0.6).
- В тексте PDF переменная в одном месте названа `prefub1` (опечатка), в остальных — `prefab1`;
  в коде используется `prefab1`.
- В логах batch-прогонов встречается безобидное сообщение лицензирования
  (`[Licensing::Module] Error: Access token is unavailable; failed to update`) — на сборку и проверки не влияет.
- `Library/`, `Temp/`, `Logs/`, `.csproj`, `.slnx` — генерируемый кэш Unity/IDE, в исходники не входят.

## Состав исходников (без кэша)

`Assets/Scripts` (3 скрипта + asmdef), `Assets/Editor` (4 файла + asmdef), `Assets/Scenes` (3),
`Assets/Prefabs` (2), `Assets/Materials` (3), `ProjectSettings/` (`activeInputHandler = 2`),
`Packages/`, `README.md`.
