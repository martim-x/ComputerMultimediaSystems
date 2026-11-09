# Лабораторная 8 — Unity, тема 8 «Программирование трансформации 3D-объектов»

Проект Unity: `lab8/`. Пять сцен строго с именами из `labs/lab8.pdf`: «Движение», «Вращение»,
«Масштабирование», «Движ_клавишами», «Константы_движения» — все в `Assets/Scenes` и включены
в Build Settings. Семь скриптов с именами из PDF: `ScriptPosition`, `Rotation_Rotate`,
`Rotation_Euler`, `Rotation_Quaternion`, `ScriptScale`, `Move_Key`, `Input_GetAxis`.

Архитектура как в `lab7/`: все сцены и материалы создаются кодом через Unity Editor API
(`Assets/Editor/Lab8ProjectBuilder.cs` и др.); сериализованный Unity YAML вручную не писался.
Для legacy-ввода (`Input.GetKey`, `Input.GetAxis`) в `ProjectSettings/ProjectSettings.asset`
выставлено `activeInputHandler: 2` (Both).

## Как это сделано (кратко)

1. **Сцены собираются кодом, а не руками.** `Assets/Editor/Lab8SceneBuilder.cs` создаёт каждую сцену
   через `EditorSceneManager.NewScene(EmptyScene)`, добавляет объекты (`GameObject.CreatePrimitive`),
   вешает скрипты, выставляет их поля и сохраняет `.unity`. Поэтому сцену можно пересоздать одной
   командой и она всегда одинаковая.
2. **Скрипты из задания — отдельные файлы** в `Assets/Scripts`, имена ровно как в PDF. Внутри —
   только то, что требует пункт: движение в `Update()`, поворот через `Rotate`/`eulerAngles`/`Quaternion`,
   масштаб через `localScale`, ввод через `Input.GetKey`/`Input.GetAxis`. Все скорости и углы —
   публичные поля, их видно и можно менять в Inspector без правки кода.
3. **Материалы** создаёт `Lab8AssetFactory.cs` (10 URP Lit материалов, чистый цвет).
4. **Меню и batch.** `Lab8ProjectBuilder.cs` даёт меню **Lab8** (собрать сцены, проверить проект,
   открыть нужную сцену) и два batch-метода `BuildAllBatch` / `ValidateBatch` — ими я собирал проект
   из терминала без графического редактора.
5. **Проверки** — `Lab8Validation.cs`: 59 штук, печатает `[LAB8][PASS]`/`[LAB8][FAIL]` и итог
   `passed=59 failed=0`. Проверяет не только «объект есть», но и числа: позицию куба после 120 кадров,
   момент выхода за кадр, расхождение euler и quaternion, смещение сфер растущим кубом в физпрогоне,
   работу `Mathf.Clamp`.
6. **Ввод.** В `ProjectSettings.asset` стоит `activeInputHandler: 2` (Both), иначе legacy-вызовы
   `Input.GetKey`/`GetAxis` в Unity 6 не работают.

Что можно потрогать в редакторе: открыть сцену → выбрать объект (`Cube_ScriptPosition`,
`RotationEuler_Cube`, `ScaleCube` и т.д.) → в Inspector видно компонент-скрипт и его поля со значениями,
с которыми он реально работает.

## Версии и окружение

| Компонент | Значение |
|---|---|
| Unity Editor | `6000.5.10f1` (revision `3bd4f66ad299`), Apple Silicon |
| Шаблон проекта | URP blank (`com.unity.render-pipelines.universal` 17.5.0) |
| Ввод | `activeInputHandler = 2` (Both: Input Manager + Input System) |
| Лицензия | Unity Personal, активирована |

## Как открыть и запустить

1. Открыть папку `lab8/` в Unity Hub редактором `6000.5.10f1`.
2. Открыть любую сцену из `Assets/Scenes` и нажать **Play**:
   - «Движение» — куб уходит вправо-вверх за край экрана примерно за 2 с (по X ~1.85 с);
   - «Вращение» — куб слева вращается вокруг Y, кубы по X+Z через eulerAngles и Quaternion
     вращаются по-разному, пара справа показывает расхождение методов, крайний правый куб
     вращается вокруг оси (1, 1, 1);
   - «Масштабирование» — растущий куб раздвигает 4 сферы;
   - «Движ_клавишами» — Capsule: **W/S** — ось Y, **A/D** — ось X, **Q/E** — ось Z;
   - «Константы_движения» — куб: **стрелки/WASD** — Translate, **мышь** — Rotate,
     вертикальный наклон ограничен 0..90°.
3. Меню **Lab8 → Собрать сцены** пересобирает все 5 сцен с нуля; **Lab8 → Проверить проект**
   запускает 59 проверок и печатает `[LAB8][PASS]` / `[LAB8][FAIL]` в Console.

## Что создано

- `Assets/Scenes/` — `Движение.unity`, `Вращение.unity`, `Масштабирование.unity`,
  `Движ_клавишами.unity`, `Константы_движения.unity` (SampleScene шаблона удалена).
- `Assets/Scripts/` — 7 скриптов из PDF + `Lab8.Runtime.asmdef`.
- `Assets/Editor/` — `Lab8ProjectBuilder` (меню + batch-точки входа `BuildAllBatch` /
  `ValidateBatch` с `EditorApplication.Exit`), `Lab8AssetFactory` (10 URP-материалов),
  `Lab8SceneBuilder` (5 сцен), `Lab8Validation` (59 автопроверок).
- `Assets/Materials/` — 10 URP Lit материалов (без текстур, чистый цвет).
- `ProjectSettings/ProjectSettings.asset` — `activeInputHandler: 2`.

## Карта пунктов `labs/lab8.pdf` (1–10)

| № | Требование PDF | Где в проекте | Как проверено (валидатор, 59 проверок) |
|---|---|---|---|
| 1 | Новый проект Unity с ресурсами по умолчанию | `lab8/` из URP blank-шаблона, `Packages/manifest.json` | `ProjectVersion.txt` 6000.5.10f1; сборка batch без ошибок |
| 2 | Cube на сцене + компонента Script с именем `ScriptPosition` | Сцена «Движение», объект `Cube_ScriptPosition`, скрипт `Assets/Scripts/ScriptPosition.cs` | PASS `movement \| Cube has ScriptPosition` |
| 3 | `Update()`: перемещение по X через `transform.position` и `Vector3(x,y,z)`; объект исчезает за краем ~2 с; движение по другим осям с другими скоростями/направлениями; скорости видны в Inspector | `ScriptPosition.Update()`: `transform.position += new Vector3(speedX, speedY, speedZ) * Time.deltaTime`, публичные поля `speedX=5, speedY=1.5, speedZ=-1` | Численно: позиция после 120 кадров ровно по формуле (x=10.000 за 2 с); выход куба за frustum камеры через `CalculateFrustumPlanes` за **1.85 с** (допуск 1.5–2.6 с); скорости ненулевые и разные |
| 4 | Сцена «Вращение»: куб слева, растянут по горизонтали, скрипт `Rotation_Rotate`, вращение вокруг Y методом `Rotate()` | `RotationRotate_Cube` (x=-6.5, scale 2.6×0.7×0.7), `Rotation_Rotate.degreesPerSecond=90` | PASS: компонент, `scale.x > scale.y`, `scale.z`, позиция слева, скорость > 0 |
| 5 | Второй куб слева, растянут по вертикали, `Rotation_Euler`: вращение вокруг X и Z одновременно, зависит от последовательности поворотов | `RotationEuler_Cube` (x=-2.4, scale 0.7×2.6×0.7), `degreesX=60, degreesZ=40`, `transform.eulerAngles += …` | PASS: компонент, `scale.y > scale.x`, позиция слева; порядок применения осей у `Quaternion.Euler` фиксирован (Z, затем X) — см. п. 7 про расхождение |
| 6 | Третий куб справа, растянут по вертикали, `Rotation_Quaternion`: поля `Quaternion` (начальный поворот) и `float` (угол), `Start()` фиксирует `transform.rotation`, `Update()` считает через `Vector3.right` и `Vector3.forward` | `RotationQuaternion_Cube` (x=+2.4, scale 0.7×2.6×0.7); поля `startRotation` (Quaternion), `angle` (float), скорости 60/40 град/с | PASS: компонент, `scale.y > scale.x`, позиция справа; ориентация считается как `startRotation * AngleAxis(angleZ, Vector3.forward) * AngleAxis(angleX, Vector3.right)` |
| 7а | Пара одинаковых объектов: eulerAngles и Quaternion, одинаковые пропорции и начальное расположение, вращение различается | `PairEuler_Cube` (x=+5.6) и `PairQuaternion_Cube` (x=+7.6): scale 0.7×2.6×0.7 у обоих, одна высота y=1.8, одинаковые скорости 60/40 | Численно: при одинаковых скоростях за 2 с ориентации расходятся на **135.3°** (порог > 15°) — вращение действительно различается |
| 7б | Вращение вокруг произвольной оси через `Quaternion.AngleAxis` и полный `Vector3(x,y,z)` | `AxisArbitrary_Cube`, тот же скрипт `Rotation_Quaternion` в режиме `ArbitraryAxis`, `arbitraryAxis = (1, 1, 1)`, 80 град/с | PASS: mode=ArbitraryAxis, ось (1,1,1) ненулевая |
| 8 | Сцена «Масштабирование»: куб по центру, `ScriptScale` (`transform.localScale`, приращение по X, затем по Y), 4 сферы по сторонам в плоскости XZ, Rigidbody с выключенной Gravity, куб раздвигает сферы | `ScaleCube` + `ScriptScale(growX=1.2, growY=0.8)`, Rigidbody useGravity=false; `PushSphere_PosX/NegX/PosZ/NegZ` на (±2.3, 1, 0)/(0, 1, ±2.3), Rigidbody useGravity=false | Физический прогон `Physics.Simulate`, 90 шагов: куб увеличен — X-сферы отодвинуты на **+1.48 м** и **+1.23 м**, режим симуляции восстановлен |
| 9 | Сцена «Движ_клавишами»: Capsule + `Move_Key`, перемещение по X, Y, Z через `Input.GetKey(KeyCode.Q)`; W/S — Y, A/D — X, Q/E — Z | `MoveKey_Capsule` + `Move_Key(speedX=3, speedY=2, speedZ=3)` | PASS: `Input.GetKey` с KeyCode.W/S/A/D/Q/E; regex-проверка соответствия клавиш осям (W:+Y, S:−Y, A:−X, D:+X, Q:+Z, E:−Z) |
| 10 | Сцена «Константы_движения»: куб + `Input_GetAxis`; `Translate(x, 0, z)` от `Input.GetAxis("Horizontal"/"Vertical")`; `Rotate(x, y, 0)` от `Input.GetAxis("Mouse Y"/"Mouse X")`; ограничение вертикали `Mathf.Clamp` 0..90 | `InputGetAxis_Cube` + `Input_GetAxis(moveSpeed=5, rotateSpeed=100, limits 0..90)`, float-переменные x, y, z из PDF | PASS: `Input.GetAxis` всех четырёх осей, `Translate(x, 0f, z)`, `Rotate(x, y, 0f)`, `Mathf.Clamp(euler.x, 0, 90)`; численно Clamp(120)=90, Clamp(−5)=0 |

## Результаты фактических проверок

Unity Editor `6000.5.10f1`, batchmode:

```bash
/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab8 \
  -executeMethod Lab8.EditorTools.Lab8ProjectBuilder.BuildAllBatch -logFile build.log
# BUILD_EXIT=0, "[Lab8][BUILD] OK", 0 ошибок компиляции (error CS: 0)

/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab8 \
  -executeMethod Lab8.EditorTools.Lab8ProjectBuilder.ValidateBatch -logFile validate.log
# VALIDATE_EXIT=0, "[LAB8][SUMMARY] passed=59 failed=0 total=59"
```

Ключевые строки лога валидатора:

```text
[LAB8][PASS] movement | Position after 120 frames matches formula | x=10.000 (ожидалось 10.000), y=3.500 (3.500), z=-2.000 (-2.000)
[LAB8][PASS] movement | Cube leaves screen in ~2 s (1.5..2.6 s) | exitTime=1.85 с
[LAB8][PASS] rotation | euler vs quaternion diverge with same speeds (>15 deg after 2 s) | divergence=135.3 deg at t=2 s
[LAB8][PASS] scale | Growing cube pushes X-side spheres outward (90 physics steps) | PushSphere_PosX:+1.48m PushSphere_NegX:+1.23m
[LAB8][PASS] constants | Mathf.Clamp limits actually bound the vertical angle to [0, 90] | Clamp(120)=90, Clamp(-5)=0
[LAB8][SUMMARY] passed=59 failed=0 total=59
```

## Известные ограничения

- Клавиатурный и мышиный ввод (сцены «Движ_клавишами», «Константы_движения») в batch-режиме
  физически невозможно нажать; соответствие клавиш осям проверено regex-анализом исходников
  и значениями публичных полей, поведение `Input.GetKey/GetAxis` задокументировано по PDF.
- Объекты сцен 1 и 2 двигаются/вращаются только во время Play: численные проверки движения и
  вращения воспроизводят формулы `Update()` на публичных полях компонентов (edit mode), а не
  записывают живую сессию Play.
- Материалы — чистые цвета URP Lit без текстур: PDF текстуры не требует.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/` — генерируемый кэш Unity, в git не входят
  (см. `lab8/.gitignore`).
