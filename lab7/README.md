# Лабораторная 7 — Unity, тема 8 «Знакомство со средой Unity»

Проект Unity: `lab7/`. Две сцены: `Assets/Scenes/Part_1.unity` (физика) и `Assets/Scenes/Part_2.unity`
(Terrain, персонаж, небо, танк). Все сцены, материалы, Terrain Layers, prefab дерева и настройки импорта
созданы кодом через Unity Editor API (`Assets/Editor/Lab7ProjectBuilder.cs`); сериализованный Unity YAML
вручную не писался.

## Версии и окружение

| Компонент | Значение |
|---|---|
| Unity Editor | `6000.5.10f1` (revision `3bd4f66ad299`), Apple Silicon |
| Шаблон проекта | `com.unity.template.urp-blank` (URP 17.5.0) |
| Render pipeline | Universal Render Pipeline, `Assets/Settings/PC_RPAsset.asset` |
| Ввод | `activeInputHandler = 2` (Both: Input Manager + Input System) |
| Blender (для исходной модели) | 5.2.2 LTS, экспорт FBX 7.4 binary |
| Лицензия | Unity Personal, активирована |

## Как открыть и запустить

1. Открыть папку `lab7/` в Unity Hub редактором `6000.5.10f1` (первый импорт создаёт `Library/`, это кэш).
2. Открыть `Assets/Scenes/Part_1.unity`, нажать **Play** — куб и сфера падают, сфера на стенде 3 прыгает,
   сфера на стенде 4 скользит по наклонной плоскости, сфера на стенде 5 остаётся над увеличенным
   коллайдером, куб на стенде 6 останавливается над невидимой областью.
3. Открыть `Assets/Scenes/Part_2.unity`, нажать **Play** — FPS-персонаж: **W/A/S/D** ходьба, **мышь**
   обзор, **Space** прыжок, **Esc** освобождает курсор (в редакторе курсор освобождается остановкой Play).
4. Меню **Lab7 → Собрать сцены** пересобирает все ассеты и обе сцены с нуля (набор и состав объектов
   повторяемого прогона совпадает, но Unity присваивает новые local fileID, поэтому файлы сцен и
   материалов меняются побайтово — см. «Результаты фактических проверок»);
   **Lab7 → Проверить проект** запускает 73 проверки и печатает `[LAB7][PASS]` / `[LAB7][FAIL]` в Console.

Обе сцены включены в Build Settings (`Part_1`, `Part_2`, index 0 и 1).

## Что создано

- `Assets/Scenes/Part_1.unity` — 4 корневых объекта: `Part1_Floor`, `Stands`, `Camera_Part1`, `Sun`;
  6 Rigidbody, 14 Collider, 20 Renderer, подписи стендов (TextMesh).
- `Assets/Scenes/Part_2.unity` — 5 корневых объектов: `Terrain`, `Player`, `Sun`, `Tank`, `Route_Markers`;
  160 Transform, 28 деревьев, трава-detail, 3 Terrain Layer, скайбокс из 6 граней.
- `Assets/Editor/` — `Lab7ProjectBuilder` (меню + batch-точки входа), `Lab7AssetFactory`
  (процедурные текстуры, материалы, Physics Materials, Terrain Layers, импорт FBX, prefab дерева),
  `Lab7SceneBuilder` (обе сцены), `Lab7Validation` (автопроверка).
- `Assets/Scripts/` — `FirstPersonController` (CharacterController, WASD + мышь, гравитация, прыжок)
  и `FirstPersonMotion` (чистая математика направления/наклона, тестируется без устройств ввода).
- `Assets/Textures/` — 12 процедурных PNG (земля, трава, камень, бетон, металлы, кора, крона, трава-билборд,
  6 граней неба). Происхождение: сгенерированы кодом, внешних источников нет.
- `Assets/Materials/` — 16 URP Lit материалов, `M_Skybox_Lab7` (шейдер `Skybox/6 Sided`),
  `M_Terrain_Lab7` (`Universal Render Pipeline/Terrain/Lit`).
- `Assets/PhysicsMaterials/` — `PM_Bouncy` (Bounciness = 1, bounce combine = Maximum) и
  `PM_ZeroFriction` (static = dynamic = 0).
- `Assets/Terrain/` — `Lab7Terrain.asset` (100 × 100, heightmap 513), `TL_Ground`, `TL_Grass`, `TL_Rock`.
- `Assets/Models/tank.fbx` + `Assets/Models/Textures/tank_camo.png` — авторская low-poly модель
  (150 мешей, 4456 треугольников, 9 материалов), импорт: Scale Factor = 1, Generate Colliders = включено,
  материалы перемаплены на URP.
- `Assets/Prefabs/Tree_Lab7.prefab` + `Tree_Lab7_Mesh.asset` — дерево одним мешем (2 подмеша: кора и крона), используется как tree prototype; меш сохранён отдельным ассетом, иначе Terrain не мог его нарисовать.

## Карта пунктов `labs/lab7.pdf` (1–32)

| № | Требование | Где в проекте | Как проверить | Статус |
|---|---|---|---|---|
| 1 | Новый 3D-проект, пакеты Characters/Environment из Standard Assets | `lab7/` создан из URP-шаблона; Standard Assets в репозитории отсутствуют | `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json` | Заменено: персонаж и окружение сделаны в проекте |
| 2 | Создать куб (`GameObject/3D Object/Cube`) | `Part_1/Stands/Stand1_DropCube/Stand1_RigidbodyCube` | Иерархия `Part_1` | Совместимо |
| 3 | Двигать/вращать/масштабировать куб (W/E/R) | Все стенды имеют ненулевые Position/Rotation/Scale; наклонный стенд 4 повёрнут на 20° | Inspector | Совместимо |
| 4 | «Походить» по сцене (ПКМ + WASD) | Редакторный режим Scene | Scene view | Совместимо (функция редактора) |
| 5 | Plane + Sphere рядом, вид из камеры, настроить ракурс | `Part1_Floor` (Plane 60 × 60), `Stand2_RigidbodySphere`, `Camera_Part1` | Scene/Game | Совместимо |
| 6 | Добавить кубу Rigidbody | `Stand1_RigidbodyCube`: Rigidbody, mass = 1 | Inspector | Совместимо |
| 7 | Куб падает в Play под гравитацией | Physics-прогон: Y 4.60 → 1.30 за 5 с, скорость в покое 0 | `Lab7/Проверить проект` | Совместимо (подтверждено расчётом физики) |
| 8 | Сфера падает после добавления Rigidbody; Use Gravity | `Stand2_RigidbodySphere`: Rigidbody + Use Gravity | Physics-прогон: Y 4.60 → 1.30 | Совместимо |
| 9 | Материал Bouncy на Sphere Collider | `PM_Bouncy` (bounciness = 1) на `Stand3_BouncySphere` и `Stand3_Platform` | Physics-прогон: максимальная вертикальная скорость 8.50 м/с | Заменено: пресет Bouncy из Standard Assets отсутствует |
| 10 | Zero Friction на плоскости + наклон | `PM_ZeroFriction` на `Stand4_SlopeRamp` и `Stand4_SliderSphere`, наклон 20° | Physics-прогон: сфера сместилась на 4.05 м | Заменено: пресет Zero Friction отсутствует |
| 11 | Сфера над кубом остаётся на кубе | `Stand5_SmallCubeMesh` + `Stand5_SphereOnExpandedCollider` | Physics-прогон: сфера в покое на Y = 1.54 | Совместимо |
| 12 | Edit Collider — увеличить размеры коллайдера | `Stand5_SmallCubeMesh`: BoxCollider 4 × 1.2 × 4 при меше 0.8 × 0.8 × 0.8 | Inspector, Physics-прогон | Совместимо |
| 13 | «Спрятанная» область: сфера + отключить Mesh Renderer | `Stand6_InvisibleColliderBlock` (MeshRenderer.enabled = false, Collider включён) | Автопроверка: renderer disabled / collider enabled | Совместимо |
| 14 | Куб останавливается над невидимой областью | `Stand6_ProbeCube` падает на скрытый блок | Physics-прогон: куб в покое на Y = 2.40 (верх коллайдера 2.0) | Совместимо |
| 15 | Наложить текстуры, сохранить сцену как `Part_1` | 10 URP-материалов с процедурными текстурами; сцена `Assets/Scenes/Part_1.unity` | Автопроверка «Visible URP materials assigned» | Заменено: текстуры процедурные, исходных нет |
| 16 | Новая сцена, удалить камеру, создать Terrain | `Part_2`: камеры в корне нет, камера — дочерняя у `Player`; `Terrain` создан через `Terrain.CreateTerrainGameObject` | Иерархия `Part_2` | Совместимо |
| 17 | Terrain: Resolution/Width/Length | `Lab7Terrain.asset`: size 100 × 16 × 100, heightmap 513 | Автопроверка «Terrain size 100 x 100» | Совместимо |
| 18 | Осмотреть рельеф, режим Play, персонаж со своей камерой | `Player/CameraPivot/MainCamera` (tag MainCamera), `FirstPersonController` | Автопроверка «Player camera» | Совместимо |
| 19 | Raise/Lower Terrain — горы по краям, ровный центр | Высотная карта: кольцевые хребты по периметру, плато в центре | Автопроверка «Heightmap has hills and plateau» (перепад 0.669) | Совместимо |
| 20 | Плато заданной высоты | Функция высоты: плато ≈ 0.10–0.13 от 16 м (≈ 1.6–2.1 м) | `Terrain` heightmap | Совместимо |
| 21 | Обзор камерой в игре | `FirstPersonController`: мышь → yaw/pitch, clamp ±85° | Автопроверка математики наклона | Совместимо |
| 22 | Передвижение WASD | `FirstPersonMotion.PlanarDirection` + `CharacterController.Move` | Автопроверка: forward yaw 0 → +Z, yaw 90 → +X, диагональ нормализована | Совместимо |
| 23 | Персонаж из `Characters/Prefabs` | `Player` с CharacterController (height 1.8, radius 0.35) | Автопроверка «Player CharacterController» | Заменено: Standard Assets отсутствуют, контроллер собственный |
| 24 | Smooth Height | Рельеф сглажен аналитически (Fbm + smoothstep, без ступеней) | Heightmap | Адаптировано: инструмент редактора заменён процедурой |
| 25 | Базовая текстура Terrain | `TL_Ground` (`ground_dirt`, tile 22 × 22), слой 0 | Автопроверка «Terrain layers >= 2» | Заменено: текстура процедурная |
| 26 | Дополнительная текстура кистью | `TL_Grass` (слой 1) и `TL_Rock` (слой 2), splatmap нарисован кодом | Автопроверка «Second terrain layer painted»: 9523 пикселя, max вес 0.68 | Заменено: исходных GrassHillAlbedo нет |
| 27 | Трава (3D-текстура) near center | Detail prototype `grass_blade`, `GrassBillboard`, 68 048 экземпляров по всей чаше плато (плотность 9 в точке старта (50, 40) и в центре) | Автопроверка «Grass detail instances» | Заменено: GrassFrond02 отсутствует |
| 28 | Деревья (Place Trees) | `Tree_Lab7.prefab` (один меш `Tree_Lab7_Mesh.asset`, ствол + крона) как tree prototype, 80 экземпляров кольцом по плато (радиус 16–47 м, обходятся танк и точка старта) | Автопроверка «Tree instances» | Заменено: Conifer_Desktop отсутствует |
| 29 | Скайбокс `Skybox/6 Sided` из 6 текстур | `M_Skybox_Lab7`, 6 граней (`_FrontTex` … `_DownTex`), назначен в `RenderSettings.skybox` | Автопроверка «Skybox has 6 textured faces» | Заменено: папки `clouds` нет, грани сгенерированы |
| 30 | Внешний 3D-объект — танк из темы 9 | `Assets/Models/tank.fbx`, экземпляр `Tank` в `Part_2` на плато | Иерархия, Inspector | Заменено: авторская low-poly модель, не модель из темы 9 |
| 31 | Scale Factor + Generate Colliders | `ModelImporter.globalScale = 1`, `addCollider = true`; в сцене scale 1.15 | Автопроверка «Tank import Generate Colliders», 150 коллайдеров | Совместимо (FBX вместо 3DS) |
| 32 | Текстуры на танк, Play, обойти танк | Материалы `M_TankCamo` и др. перемаплены на URP; камера персонажа рядом с танком | Автопроверка «Tank camo material assigned» (11 рендереров) | Совместимо |

## Замены отсутствующих исходников

- **Standard Assets (Characters, Environment)** — в репозитории отсутствуют; FPS-контроллер и окружение
  реализованы в проекте (`FirstPersonController`, примитивы, процедурные материалы).
- **Пресеты Bouncy / Zero Friction** — созданы как `PhysicsMaterial` ассеты с теми же параметрами.
- **Папка `clouds`** — нет; 6 граней скайбокса сгенерированы процедурно (единая функция неба,
  бесшовные направления).
- **Текстуры ландшафта (SandAlbedo, GrassHillAlbedo, GrassFrond02, Conifer_Desktop)** — нет;
  процедурные текстуры и собственный prefab дерева.
- **Танк из темы 9 и 3ds Max** — на macOS 3ds Max отсутствует; используется авторская low-poly модель
  `tank.fbx` (Blender 5.2.2), камуфляжная текстура `Textures/tank_camo.png` лежит рядом с FBX.
- **Формат 3DS** — заменён на FBX (штатный импорт Unity, сохраняет UV и материалы).

## Результаты фактических проверок

Unity Editor `6000.5.10f1`, batchmode, финальный прогон:

```bash
/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab7 \
  -executeMethod Lab7.EditorTools.Lab7ProjectBuilder.BuildAllBatch -logFile build.log
# EXIT=0, [Lab7][BUILD] OK, 0 ошибок компиляции

/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab7 \
  -executeMethod Lab7.EditorTools.Lab7ProjectBuilder.ValidateBatch -logFile validate.log
# EXIT=0, [LAB7][SUMMARY] passed=73 failed=0 total=73
```

| Проверка | Результат |
|---|---|
| Компиляция C# | 0 ошибок |
| Сцены и ассеты | `Part_1`, `Part_2`, `Lab7Terrain.asset`, скайбокс, Physics Materials — на месте |
| Build Settings | обе сцены включены |
| Part_1 компоненты | 6 Rigidbody с Use Gravity, Bouncy = 1, Zero Friction = 0, наклон 20°, BoxCollider 4 × 1.2 × 4, скрытый renderer, URP-материалы с `_BaseMap` |
| Part_1 физика (`Physics.Simulate`, 300 шагов × 1/60) | куб 4.60 → 1.30; сфера 4.60 → 1.30; отскок 8.50 м/с; скольжение 4.05 м; сфера на коллайдере Y = 1.54; куб над невидимым блоком Y = 2.40; покой vy = 0 |
| Part_2 Terrain | 100 × 100, heightmap 513, 3 слоя, 9523 пикселя второго слоя, 68 048 экземпляров травы, 80 деревьев; трава есть в центре и под игроком |
| Part_2 персонаж | CharacterController 1.8, `FirstPersonController`, камера под `CameraPivot` с тегом MainCamera |
| Part_2 танк | 150 рендереров, 150 коллайдеров, все материалы URP, камуфляж назначен, bounds min Y = 2.78 при грунте 2.76 |
| Повторная сборка | файловый состав не меняется (169 файлов до и после), но 22 сцены/материала/terrain перезаписываются с новыми local fileID Unity, поэтому git видит их как изменённые; повторная валидация снова 70/70 |
| Режим симуляции физики | `ProjectSettings/DynamicsManager.asset` → `m_SimulationMode: 0` (Fixed Update); валидатор проверяет, что Script-режим не остаётся в проекте |
| Unity CLI | `unity projects verify lab7 --expect-editor 6000.5.10f1` → `"errors": [], "warnings": []`, exit 0 |
| Blender-проверка FBX | 150 мешей, 4456 треугольников, 9 материалов, текстура `tank_camo.png` найдена |

## Известные ограничения

- Интерактивная прогулка в Play Mode вручную не записывалась; batch-скрипт PlayMode-прогулки
  был удалён после зависания процесса Unity на индексации QuickSearch (`ArgumentOutOfRangeException`
  в `SearchDatabase.EnumerateAll`), поэтому корректность ходьбы подтверждена проверками компонентов,
  чистой математики движения и физическим прогоном, а не записью игрового сеанса.
- Скриншоты и видео не создавались: в `labs/lab7.pdf` они не требуются.
- Исходные Standard Assets, `clouds`, текстуры ландшафта и модель танка темы 9 в репозитории отсутствуют;
  все они заменены ассетами проекта, что отмечено в таблице.
- `Library/`, `Temp/`, `Logs/` — генерируемый кэш Unity, в исходники не входят (см. `lab7/.gitignore`).

## Состав исходников (без кэша)

`Assets/Editor` (4 файла), `Assets/Scripts` (2 + asmdef), `Assets/Scenes` (2), `Assets/Materials` (16),
`Assets/Textures` (12 PNG), `Assets/PhysicsMaterials` (2), `Assets/Terrain` (3 слоя + TerrainData),
`Assets/Prefabs` (1), `Assets/Models` (FBX + текстура), `ProjectSettings/`, `Packages/`, `README.md`, `STATUS.md`.
