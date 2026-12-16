# Greywind Shader Lab

Корень Unity — каталог `Shader Lab` внутри репозитория. Относительные пути в документации отсчитываются от него. Правила LFS расположены рядом с `Assets`. Перед импортом новой копии прочитай [GIT_LFS.md](GIT_LFS.md).

Один автономный проект Unity 7 Alpha для ПК. Курс на русском языке соединяет HLSL, Shader Graph, URP и проверку графики на реальном маршруте Greywind. В комплекте — план, учебные листы и технические задания. Сцены, шейдеры и замеры должен создать агент в редакторе.

## Быстрый запуск разработки

1. Установи Git LFS, в корне клона выполни `git lfs install --local`, `git lfs pull` и `git lfs fsck`. Проверь [среду](ENVIRONMENT.md).
2. Открой `Shader Lab` в Unity 7000.0.0a23, выбери `Assets/Course/00_Start/Calibration.unity` и нажми Play. Сверь [кадр](Evidence/S00/Calibration.png) и [отчёт S00](Evidence/S00.md). Для следующей сессии см. [стартовые запросы](START_HERE.md).
3. После S01 собери L01–L03 и пройди пилотный сценарий из [плана разработки](ROADMAP.md). Выдели учебную ветку по [памятке](STUDY.md).
4. Для продолжения достаточно строки из [передачи работы](HANDOFF.md), карточки активной темы и правил из [AGENTS.md](AGENTS.md).

## Навигация

| Задача | Документ |
|---|---|
| Выбрать тему и посмотреть календарь | [COURSE.md](COURSE.md) |
| Уточнить цели и границы | [REQUIREMENTS.md](REQUIREMENTS.md) |
| Структура, исполняемые компоненты, сцены | [ARCHITECTURE.md](ARCHITECTURE.md) · [SCENES.md](SCENES.md) |
| Художественные ориентиры и ассеты | [ART.md](ART.md) · [ASSETS.md](ASSETS.md) |
| Сборка, ограничения и принятые решения | [ENVIRONMENT.md](ENVIRONMENT.md) · [DECISIONS.md](DECISIONS.md) |
| Организация каждого урока | [AUTHORING.md](AUTHORING.md) · [шаблон](Templates/LESSON.md) |
| Тесты, замеры, итоговый проект | [ACCEPTANCE.md](ACCEPTANCE.md) · [PERFORMANCE.md](PERFORMANCE.md) · [FINAL.md](FINAL.md) |
| Состояние | [PROGRESS.md](PROGRESS.md) · [HANDOFF.md](HANDOFF.md) |
| Источники | [REFERENCES.md](REFERENCES.md) |

В Lessons находятся листы учащегося. В Tasks — внутренние задания разработчику. В Templates — формы для копирования. Результаты проверок находятся в Evidence, текущие статусы — в [PROGRESS.md](PROGRESS.md).
