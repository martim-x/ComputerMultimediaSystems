# Unity lab7 — статус

Обновлено: 2026-11-02 19:47 (Europe/Minsk). Проект перенесён из worktree в основной checkout репозитория.

## Где следить за прогрессом

| Что | Где |
|---|---|
| Постоянный статус лабы | `lab7/STATUS.md` |
| Живой чек-лист этапов в Hermes | список задач в текущей беседе |
| Логи прогонов | `~/.hermes/cache/scratch/lab7-main-build1.log`, `lab7-main-build2.log`, `lab7-main-validate.log` |
| Внешний Kanban/дашборд | не создавался |

## Состояние

| Этап | Статус | Проверенный результат |
|---|---|---|
| Проект Unity | Готово | `lab7/`, Unity `6000.5.10f1` (arm64), URP 17.5.0 |
| Модель танка | Готово | `Assets/Models/tank.fbx` + `Textures/tank_camo.png`; Blender 5.2.2: 150 мешей, 4456 треугольников, 9 материалов, текстура найдена |
| Part_1 — физика | Готово | `Assets/Scenes/Part_1.unity`: 4 корневых объекта, 6 Rigidbody, 14 Collider, 6 подписанных стендов |
| Part_2 — Terrain/персонаж/танк | Готово | Terrain 100×100 (heightmap 513, 3 слоя), 80 деревьев, 68 048 экземпляров травы (в т.ч. в центре и под игроком), скайбокс 6 граней, FPS-персонаж, FBX-танк |
| README и карта пунктов 1–32 | Готово | `lab7/README.md` |
| Автопроверка | Готово | `Lab7/Проверить проект` → 73/73 PASS, exit 0 |
| Перенос в основной checkout | Готово | 169 файлов, состав совпадает с проверенной копией; шаблонные `SampleScene`/`TutorialInfo` убраны |
| Скриншоты/видео | Не создавались | В `labs/lab7.pdf` не требуются; в README/STATUS это указано |
| Коммит/push | Не выполнялись | По правилу — только по отдельному запросу |

## Фактические проверки (основной checkout)

- `BuildAllBatch` (batchmode): exit 0, `[Lab7][BUILD] OK`, 0 ошибок компиляции.
- `ValidateBatch`: exit 0, `[LAB7][SUMMARY] passed=73 failed=0 total=73`.
- Повторный `BuildAllBatch`: файловый состав не меняется (169 → 169), но 22 сцены/материала/terrain перезаписываются с новыми local fileID Unity — это зафиксировано в README, «побайтовой» идемпотентности нет.
- Исправленный дефект (деревья): префаб дерева хранил меш как рантайм-объект, в префабе оставался `m_Mesh: {fileID: 0}`, поэтому 80 tree instances не рисовались. Меш вынесен в `Assets/Prefabs/Tree_Lab7_Mesh.asset`, дерево собрано одним мешем (2 подмеша), после пересборки деревья видны на кадрах Part_2.
- Исправленный дефект: валидатор оставлял в `ProjectSettings/DynamicsManager.asset` режим симуляции `Script` (m_SimulationMode: 2), из-за чего в Play-режиме физика не считалась и объекты не падали. Режим возвращён в `FixedUpdate`, валидатор теперь восстанавливает его в `finally` и проверяет отдельным assert (71-я проверка).
- Unity CLI: `unity projects verify lab7 --expect-editor 6000.5.10f1` → `"errors": []`, `"warnings": []`, exit 0.
- Физика Part_1 (`Physics.Simulate`, 300 шагов по 1/60): куб и сфера 4.60 → 1.30; отскок 8.50 м/с; скольжение по наклону 4.05 м; сфера на расширенном коллайдере Y = 1.54; куб над невидимым блоком Y = 2.40; в покое vy = 0.
- Сцена Part_2: Terrain size (100, 16, 100), heightmap 513, 3 слоя, второй слой 9523 пикселя (max вес 0.68), 3956 экземпляров травы, 28 деревьев, скайбокс 6/6 граней; танк — 150 рендереров, 150 коллайдеров, все материалы URP, bounds min Y = 2.78 при грунте 2.76.

## Ограничения

- Batch-проба PlayMode-прогулки удалена: процесс Unity завис на индексации QuickSearch (`ArgumentOutOfRangeException` в `SearchDatabase.EnumerateAll`), доказательств корректности прогулки не получено. Ходьба/обзор подтверждены проверками компонентов, чистой математики движения (`FirstPersonMotion`) и физическим прогоном, но не записью игрового сеанса.
- Standard Assets, папка `clouds`, исходные текстуры ландшафта и модель танка темы 9 отсутствуют — заменены ассетами проекта (подробно в `README.md`).
- `lab7/Library` и прочие кэши исключены через `lab7/.gitignore`.

## Воспроизведение

```bash
/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab7 \
  -executeMethod Lab7.EditorTools.Lab7ProjectBuilder.BuildAllBatch -logFile build.log

/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -projectPath lab7 \
  -executeMethod Lab7.EditorTools.Lab7ProjectBuilder.ValidateBatch -logFile validate.log
```

В редакторе: меню **Lab7 → Собрать сцены**, **Lab7 → Проверить проект**.
