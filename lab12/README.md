# ЛР12. Выстрелы танка и обработка попаданий в Unity

[Методичка №12](../labs/lab12.pdf) · Unity **6000.5.10f1**, URP, ввод **Both**.

## Запуск

1. Добавьте папку `lab12` в Unity Hub и откройте `Assets/Scenes/выстрелы.unity`. Проект не зависит от соседнего `lab11`.
2. Нажмите **Play**, щёлкните в **Game** и нажмите **Space**. Если не менять прицел перед первым выстрелом, снаряд летит к центральному оранжевому блоку `Goal 1`. При контакте блок отталкивается, снаряд скрывается, появляется эффект со звуком.
3. `W/A/S/D` или стрелки двигают и поворачивают корпус, мышь управляет башней и стволом. Поверните башню к боковому блоку и нажмите **Space** снова. При промахе снаряд удалится по таймеру. `B` сохраняет функцию ЛР11.

## Как сделано

| Пункт | Реализация |
|---|---|
| 1–3 | Сцена «выстрелы» сохранена отдельно на основе «Управление танком» из ЛР11 вместо отсутствующего проекта из темы 9. Снаряд `Assets/Lab12/Prefabs/core.prefab` – цветная сфера с коллайдером и кинематическим `Rigidbody`, заранее на сцене не размещён. |
| 4–6 | `TankFireController` на `Barrel` имеет публичную ссылку `shellPrefab`. При `Space` он вызывает `Instantiate` в точке `Muzzle`, смещённой от Pivot ствола в локальном направлении +Z; положение и ориентация наследуют повороты корпуса и башни. |
| 7–9 | В `ShellProjectile` скорость задаётся полем `float speed`. Перемещение выполняется в `FixedUpdate` через `Rigidbody.MovePosition` вместо трансформации в `Update`, чтобы сохранить физические контакты. `Start` вызывает `Destroy` с задержкой. |
| 10–13 | Три цели с разными именами имеют общий тег `goal` и динамические `Rigidbody`. `OnCollisionEnter` скрывает снаряд через `Renderer.enabled = false` и создаёт `explosion1` в точке контакта. Взамен отсутствующего Standard Assets используется локальный префаб частиц со spatial-звуком `explosion.wav`. |
| 14–15 | В трёх точках карты работают зацикленные системы частиц. Проверены физический контакт, смещение цели, появление эффекта с назначенным звуком, скрытие и удаление снаряда. |

## Источники звука

- `explosion.wav` – `dull_explosion.wav` из [Various Sound Effects](https://opengameart.org/content/various-sound-effects-0), Spring Spring, CC0. Звучит при попадании, не при нажатии `Space`.
- `ambience.wav` – [Wind Whoosh Loop](https://opengameart.org/content/wind-whoosh-loop), SketchMan3, CC0.
- `engine.wav` – [Engine loop (heavy vehicle/tank)](https://opengameart.org/content/engine-loop-heavy-vehicletank), Nayckron, [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/).
- `impact.wav` – `small_rock_impact.wav` из [Various Sound Effects](https://opengameart.org/content/various-sound-effects-0), Spring Spring, CC0.

Клипы переведены в моно WAV, 48 кГц; уровни подстроены под сцену. Двигатель плавно включается при движении или повороте корпуса; наведение одной мышью его не запускает.

## Проверка и пересборка

В Unity: **Window → General → Test Runner → PlayMode → Run All**. Два теста проверяют физическое попадание по центральной цели и выстрел из повёрнутого ствола с удалением по таймеру при промахе. Нажатие клавиш и звук на слух в пакетном режиме не проверялись.

Сцена уже сохранена. Меню **Lab 12 → Build copied Lab 11 scene** пересобирает её из локальной базы в этом же проекте (`Lab12.Editor.Lab12Batch.BuildAllBatch`). Код и ассеты стрельбы лежат в `Assets/Lab12/`, тесты – в `Assets/Tests/PlayMode/`.
