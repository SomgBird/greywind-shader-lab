# Scene Registry for Agent

Paths are planned relative to the Unity root. Service IDs are S01/Hub and S01/Calibration. In the general list, Hub comes first, followed by Calibration and the Baseline SampleScene. In S01 Player, the first two scenes are built. Additional L23 scenes are not standalone lessons.

When a topic is ready, verify its line in [Catalog.json](Assets/Course/00_Start/Catalog.json) against COURSE and this table. Add the scene to the build, set `installed` to true, and run **Greywind → S01 → Validate catalog**. In Player, the button requires both the flag and the presence of the path in the build. For direct entry, the scene initializes its own tooling independently.

| ID | Main Scene | Reference File Names |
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

Use Assets/Course/00_Start/Hub.unity and Assets/Course/00_Start/Calibration.unity for S01. For L23, give the nine auxiliary scenes names Sector_00…Sector_22 based on the pair of indices 0–2. Store these scenes under Scenes/Sectors in lesson 23. Verify their availability in the build via a production-ready loading mechanism.
