# Среда Greywind Shader Lab · 16.12.2026

Один проект в `Shader Lab/` относительно корня Git. Команды Unity и пути документации относятся к этому каталогу. Таблица ниже фиксирует исходную [среду S00](Evidence/S00.md). Актуальные сцены и команды — в [отчёте S01](Evidence/S01.md).

| Параметр | Результат S00 |
|---|---|
| Unity Editor | 7000.0.0a23 (44b2333ec962), x64. ProjectVersion совпадает. Лицензионный клиент подтвердил права редактора |
| ОС и цель | Windows 11 CoreSingleLanguage 10.0.26300 x64, WindowsStandaloneSupport, StandaloneWindows64, CoreCLR |
| CPU, RAM | AMD Ryzen 5 5600 6-Core, 32694 МБ по SystemInfo |
| GPU, драйвер | NVIDIA GeForce RTX 5060 Ti, 16050 МБ видеопамяти, 32.0.16.2101, Editor Direct3D 12 (level 12.2) |
| Интеграция | Unity CLI 1.3.0, com.unity.pipeline 1.1.0, Unity Test Framework 1.9.0 |
| Пакеты графики | Universal RP, Core RP, Universal RP Config и Shader Graph 17.7.0 из поставки редактора. См. [manifest](Packages/manifest.json) и [lock](Packages/packages-lock.json) |
| Ввод, камера | Input System 7.0.0. Фиксированная перспективная Main Camera, FOV 34°, near 0.1, far 50. Управление относится к S01 |
| Рендер | Quality → PC → PC_RPAsset → PC_Renderer, UniversalRenderer Forward. Graphics fallback не назначен. Linear, HDR включён в URP, MSAA 1×, render scale 1, динамическое разрешение и постобработка камеры выключены. Forward+ отложен до L21 |
| Материал и свет | Universal Render Pipeline/Lit, один материал, один белый Directional Light, intensity 1.6, мягкие тени, фиксированный AmbientMode.Flat |
| Сериализация | Force Text, Visible Meta Files. Исходная SampleScene сохранена. Calibration первая в общем списке сцен |
| Дополнительные функции | В S00 проверен штатный Lit. Собственные HLSL, Shader Graph, custom nodes, проходы Render Graph, BRG, compute, indirect и GPU timing — UNVERIFIED, отдельных стендов ещё нет |
| Известные проблемы | Два несовместимых пакета Unity AI исключены через UPM, см. [D07](DECISIONS.md). Предупреждения Rider, Pipeline и URP перечислены в отчёте |

## Репозиторий и повторение

Git 2.54.0.windows.1, Git LFS 3.7.1. В начале S01 локальные `main` и `origin/main` указывали на `ebf0a93` с результатами S00. Индекс был чист. S01 зафиксирован локально в main поверх этой ревизии. Фильтры LFS активны, `git lfs fsck` прошёл, файлов LFS нет. Хуки не менялись.

В S01 версии не менялись. В сборке Hub первая, Calibration вторая. Управление — Input System, экранный Canvas uGUI, встроенный шрифт LegacyRuntime. Экспозиция фиксирована без постобработки. Студия 34°, берег 60°, кадр 1280×720. О настройке постоянного фонового света см. [D08](DECISIONS.md).

После публикации нужной ревизии клонировать соответствующую ветку по [GIT_LFS.md](GIT_LFS.md), выполнить в корне клона `git lfs install --local`, `git lfs pull`, `git lfs fsck` и `git lfs ls-files`. Открыть именно `Shader Lab` в указанном Editor. Свежий клон и передача объектов LFS на GitHub остаются проверками R01.

Перед изменением версии сохранить рабочую ревизию и проверять обновление на изолированной копии. Сравнить импорты, графы и API, повторить L01, L06, L08, L21, L22 и L26 в доступной части. Для отката вернуться к исходной копии без открытия обновлённых файлов старым редактором.
