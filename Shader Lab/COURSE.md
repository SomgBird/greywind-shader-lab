# Greywind Shader Lab · программа

Один проект Unity 7.0 Alpha, URP, 25 практикумов и один финал. 96 обычных часов с готовыми сценами. Цель — самостоятельно проектировать игровой материал, понимать работу GPU и проверять цену эффекта в сборке. Нужны опыт C#, базовое владение Unity и векторами. Остальное вводится в опытах. Таблица разделяет задания учащегося и внутренние инструкции автору.

| ID | Занятие | Часы | Инструмент | Полезно пройти | Для агента |
| --- | --- | --- | --- | --- | --- |
| 01 | [От меша к пикселю](Lessons/01_FirstFrame.md) | 2 ч | HLSL + Graph | 00 | [L01](Tasks/01_FirstFrame.md) |
| 02 | [Координаты и нормали](Lessons/02_Spaces.md) | 2,5 ч | HLSL + Graph | 01 | [L02](Tasks/02_Spaces.md) |
| 03 | [Полоса прилива](Lessons/03_Masks.md) | 2 ч | Гибрид | 01 02 | [L03](Tasks/03_Masks.md) |
| 04 | [Почему мерцает тропа](Lessons/04_Sampling.md) | 2,5 ч | HLSL + Graph | 02 03 | [L04](Tasks/04_Sampling.md) |
| 05 | [Сухой и мокрый сланец](Lessons/05_Lighting.md) | 3 ч | HLSL + Graph | 02 03 04 | [L05](Tasks/05_Lighting.md) |
| 06 | [Листва, глубина и тени](Lessons/06_Passes.md) | 3 ч | ShaderLab + Graph | 04 05 | [L06](Tasks/06_Passes.md) |
| 07 | [Ветер и приземление](Lessons/07_Wind.md) | 2 ч | HLSL + Graph + C# | 02 03 06 | [L07](Tasks/07_Wind.md) |
| 08 | [Полноэкранный проход](Lessons/08_Screen.md) | 3 ч | Graph + HLSL + C# | 02 04 06 | [L08](Tasks/08_Screen.md) |
| 09 | [Камень, мрамор и облака](Lessons/09_SurfaceLab.md) | 3 ч | HLSL + Graph | 03 04 | [L09](Tasks/09_SurfaceLab.md) |
| 10 | [Свет в предметном CGI](Lessons/10_ChromeRoom.md) | 3,5 ч | Гибрид | 05 06 09 | [L10](Tasks/10_ChromeRoom.md) |
| 11 | [Глубина пейзажа Bryce](Lessons/11_IslandSky.md) | 3,5 ч | Гибрид | 05 08 09 | [L11](Tasks/11_IslandSky.md) |
| 12 | [Затопленная обсерватория](Lessons/12_MirrorBay.md) | 4 ч | Graph + HLSL + C# | 08 10 11 | [L12](Tasks/12_MirrorBay.md) |
| 13 | [Дрожание вершин и UV](Lessons/13_PS1Geometry.md) | 3 ч | HLSL + Graph | 02 04 06 | [L13](Tasks/13_PS1Geometry.md) |
| 14 | [Виртуальное разрешение и цвет](Lessons/14_PS1Color.md) | 3 ч | Graph + HLSL | 04 08 13 | [L14](Tasks/14_PS1Color.md) |
| 15 | [Лес начала двухтысячных](Lessons/15_PS2Grove.md) | 3 ч | Graph + HLSL | 05 06 08 14 | [L15](Tasks/15_PS2Grove.md) |
| 16 | [Мох на прибрежном уступе](Lessons/16_RockMoss.md) | 3 ч | Graph + HLSL | 02 03 04 05 | [L16](Tasks/16_RockMoss.md) |
| 17 | [Глубина хвойного леса](Lessons/17_ForestPath.md) | 4 ч | Graph + HLSL | 06 07 16 | [L17](Tasks/17_ForestPath.md) |
| 18 | [Море, ручей и водопад](Lessons/18_FallsDivide.md) | 5 ч | Graph + HLSL | 04 06 08 16 | [L18](Tasks/18_FallsDivide.md) |
| 19 | [Снег и подземный переход](Lessons/19_SnowAndCave.md) | 4 ч | Graph + C# | 05 08 16 17 | [L19](Tasks/19_SnowAndCave.md) |
| 20 | [Лес до горизонта](Lessons/20_RidgeView.md) | 3 ч | Graph + C# | 04 08 17 19 | [L20](Tasks/20_RidgeView.md) |
| 21 | [От тысячи до 50 тысяч деревьев](Lessons/21_ForestScale.md) | 4 ч | C# + HLSL | 07 17 20 | [L21](Tasks/21_ForestScale.md) |
| 22 | [Отсечение травы на GPU](Lessons/22_GrassCompute.md) | 5 ч | Compute HLSL + C# | 02 07 20 21 | [L22](Tasks/22_GrassCompute.md) |
| 23 | [Швы и точность большого мира](Lessons/23_SectorCrossing.md) | 4 ч | C# + HLSL | 07 18 19 20 | [L23](Tasks/23_SectorCrossing.md) |
| 24 | [Поведение жителей порта](Lessons/24_PortSimulation.md) | 4 ч | C# + Profiler | 20 21 | [L24](Tasks/24_PortSimulation.md) |
| 25 | [Сколько стоит толпа](Lessons/25_HarbourCrowd.md) | 5 ч | C# + HLSL + Graph | 07 21 22 24 | [L25](Tasks/25_HarbourCrowd.md) |
| 26 | [Целостный игровой маршрут](Lessons/26_GreywindRoute.md) | 12 ч | Все инструменты | 08 12 15 19 23 25 | [L26](Tasks/26_GreywindRoute.md) |

## Вехи

- **Основы графики · 20 ч**. Провести данные от меша до пикселя, локализовать ошибку и сопоставить ручной шейдер с графом.
- **RetroCGI и Bryce · 14 ч**. Собрать «Затопленную обсерваторию» и доказать устойчивость изображения в 15-секундном облёте.
- **PS1 и PS2 · 9 ч**. Разделить геометрию, выборку и цвет. Сохранить читаемость прыжка в двух поколениях стилизации.
- **Природа Greywind · 16 ч**. Пройти лесную кромку, воду, снег и пещеру с камерой платформера.
- **Большие сегменты · 16 ч**. Проверить два ракурса, размер сцены, тиражирование и точность на границе.
- **Массовые NPC · 9 ч**. Отделить значимость агента от качества отображения. Проверить прибытие к маяку без камеры.
- **Итоговый маршрут · 12 ч**. Защитить один авторский стиль на непрерывном маршруте и проверить переносимость.

## План на 16 недель

В каждой строке 6 часов. У длинного занятия в скобках обозначено время внутри него. Эти интервалы можно сдвигать до удобной точки сохранения. При 4 часах в неделю те же 96 часов займут 24 недели.

| Неделя | Работа |
| --- | --- |
| 1 | 01  FirstFrame   ·   02  Spaces   ·   03  Masks (0:00–1:30) |
| 2 | 03  Masks (1:30–2:00)   ·   04  Sampling   ·   05  Lighting |
| 3 | 06  Passes   ·   07  Wind   ·   08  Screen (0:00–1:00) |
| 4 | 08  Screen (1:00–3:00)   ·   09  SurfaceLab   ·   10  ChromeRoom (0:00–1:00) |
| 5 | 10  ChromeRoom (1:00–3:30)   ·   11  IslandSky |
| 6 | 12  MirrorBay   ·   13  PS1Geometry (0:00–2:00) |
| 7 | 13  PS1Geometry (2:00–3:00)   ·   14  PS1Color   ·   15  PS2Grove (0:00–2:00) |
| 8 | 15  PS2Grove (2:00–3:00)   ·   16  RockMoss   ·   17  ForestPath (0:00–2:00) |
| 9 | 17  ForestPath (2:00–4:00)   ·   18  FallsDivide (0:00–4:00) |
| 10 | 18  FallsDivide (4:00–5:00)   ·   19  SnowAndCave   ·   20  RidgeView (0:00–1:00) |
| 11 | 20  RidgeView (1:00–3:00)   ·   21  ForestScale |
| 12 | 22  GrassCompute   ·   23  SectorCrossing (0:00–1:00) |
| 13 | 23  SectorCrossing (1:00–4:00)   ·   24  PortSimulation (0:00–3:00) |
| 14 | 24  PortSimulation (3:00–4:00)   ·   25  HarbourCrowd |
| 15 | 26  GreywindRoute (0:00–6:00) |
| 16 | 26  GreywindRoute (6:00–12:00) |

## Короткий путь

Сначала 01–08, затем 16–19. Получится 36 часов. Нужные примеры шума, неба, морской поверхности и событий предоставляет автор через Shared. Затем 09–15, 20–26. Для творческой итоговой сцены полезны все предыдущие опыты. Технически любая установленная тема открывается самостоятельно.

[Обучение и работа с ветками](STUDY.md) · [Условия итоговой работы](FINAL.md) · [Ресурсы](REFERENCES.md)
