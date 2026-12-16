# Реестр сцен для агента

Пути запланированы относительно корня Unity. Служебные ID — S01/Hub и S01/Calibration. В общем списке первой стоит Hub, затем Calibration и исходная SampleScene. В S01 Player собран с первыми двумя сценами. Дополнительные сцены L23 не являются самостоятельными уроками.

Когда тема готова, сверь её строку в [Catalog.json](Assets/Course/00_Start/Catalog.json) с COURSE и этой таблицей. Добавь сцену в сборку, выставь `installed` и выполни **Greywind → S01 → Validate catalog**. В Player кнопка требует одновременно флаг и наличие пути в сборке. Для прямого входа сцена инициализирует свою оснастку самостоятельно.

| ID | Основная сцена | Опорные имена файлов |
| --- | --- | --- |
| L01 | `Assets/Course/01_Foundations/01_FirstFrame/Scenes/FirstFrame.unity` | `VertexTint.shader + VertexTint.shadergraph` |
| L02 | `Assets/Course/01_Foundations/02_Spaces/Scenes/Spaces.unity` | `SpaceProbe.shader + UpMask.hlsl` |
| L03 | `Assets/Course/01_Foundations/03_Masks/Scenes/Masks.unity` | `TideBand.hlsl + Shore.shadergraph` |
| L04 | `Assets/Course/01_Foundations/04_Sampling/Scenes/Sampling.unity` | `PathSampling.shader + GridAA.hlsl` |
| L05 | `Assets/Course/01_Foundations/05_Lighting/Scenes/Lighting.unity` | `SlateLight.hlsl + WetSlate.shadergraph` |
| L06 | `Assets/Course/01_Foundations/06_Passes/Scenes/Passes.unity` | `NeedleCutout.shader + Coverage.hlsl` |
| L07 | `Assets/Course/01_Foundations/07_Wind/Scenes/Wind.unity` | `Bend.hlsl + LandingImpulse.cs` |
| L08 | `Assets/Course/01_Foundations/08_Screen/Scenes/Screen.unity` | `DepthView.shadergraph + DepthViewFeature.cs` |
| L09 | `Assets/Course/02_RetroCGI/09_SurfaceLab/Scenes/SurfaceLab.unity` | `SurfaceNoise.hlsl + Marble.shadergraph` |
| L10 | `Assets/Course/02_RetroCGI/10_ChromeRoom/Scenes/ChromeRoom.unity` | `StudioResponse.hlsl + Glass.shadergraph` |
| L11 | `Assets/Course/02_RetroCGI/11_IslandSky/Scenes/IslandSky.unity` | `Aerial.hlsl + IslandSky.shadergraph` |
| L12 | `Assets/Course/02_RetroCGI/12_MirrorBay/Scenes/MirrorBay.unity` | `BayWater.shadergraph + MirrorProfile.asset` |
| L13 | `Assets/Course/03_Console/13_PS1Geometry/Scenes/PS1Geometry.unity` | `RetroProjection.hlsl + AffineRoad.shader` |
| L14 | `Assets/Course/03_Console/14_PS1Color/Scenes/PS1Color.unity` | `Quantize.hlsl + RetroFrame.shadergraph` |
| L15 | `Assets/Course/03_Console/15_PS2Grove/Scenes/PS2Grove.unity` | `Grove.shadergraph + SoftGlint.hlsl` |
| L16 | `Assets/Course/04_Greywind/16_RockMoss/Scenes/RockMoss.unity` | `RockMoss.shadergraph + CoverWeights.hlsl` |
| L17 | `Assets/Course/04_Greywind/17_ForestPath/Scenes/ForestPath.unity` | `ForestCanopy.shadergraph + PineLOD.prefab` |
| L18 | `Assets/Course/04_Greywind/18_FallsDivide/Scenes/FallsDivide.unity` | `WaterContact.hlsl + Falls.shadergraph` |
| L19 | `Assets/Course/04_Greywind/19_SnowAndCave/Scenes/SnowAndCave.unity` | `SnowCap.shadergraph + CaveBlend.cs` |
| L20 | `Assets/Course/05_OpenWorld/20_RidgeView/Scenes/RidgeView.unity` | `RidgeLOD.prefab + FarForest.shadergraph` |
| L21 | `Assets/Course/05_OpenWorld/21_ForestScale/Scenes/ForestScale.unity` | `ForestPopulation.cs + ForestProfiles.asset` |
| L22 | `Assets/Course/05_OpenWorld/22_GrassCompute/Scenes/GrassCompute.unity` | `GrassCull.compute + IndirectGrass.cs` |
| L23 | `Assets/Course/05_OpenWorld/23_SectorCrossing/Scenes/SectorCrossing.unity` | `SectorOrigin.cs + StablePhase.hlsl` |
| L24 | `Assets/Course/06_Crowds/24_PortSimulation/Scenes/PortSimulation.unity` | `PortScheduler.cs + CrowdRecorder.cs` |
| L25 | `Assets/Course/06_Crowds/25_HarbourCrowd/Scenes/HarbourCrowd.unity` | `CrowdPose.hlsl + CrowdView.cs` |
| L26 | `Assets/Course/07_Final/26_GreywindRoute/Scenes/GreywindRoute.unity` | `GreywindRoute.unity + LookProfiles/` |

Для S01 используются Assets/Course/00_Start/Hub.unity и Assets/Course/00_Start/Calibration.unity. Для L23 дать девяти вспомогательным сценам имена Sector_00…Sector_22 по паре индексов 0–2. Хранить внутри Scenes/Sectors темы 23. Проверить их доступность в сборке через реально используемый механизм загрузки.
