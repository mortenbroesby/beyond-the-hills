- [x] 1. Trace decorative scatter separately from real plants and discoveries.
- [x] 2. Add sparse, varied bushes on the Meadow journey while preserving occupancy and gameplay.
- [x] 3. Check portrait, landscape and distance views, strict validation and player evidence.

## Player comparison · 26 December 2026

Decisions 09 and 27. In Landscape.Populate the chance of a decorative plant or rock on eligible River Meadow ground falls from 21% to 5.5%. Bushes share two meshes and vary in rotation, width and height. The first wide view showed straight rows, so the final placement mixes the two cell coordinates independently of tree placement. RefreshGroves still hides decorations on occupied ground. WoodlandPlots retains the distinct gatherable flowers.

| [After the grass change](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/After.png) | [With shrubs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/Shrubs.png) |
| --- | --- |
| ![Scattered sprigs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/After.png?raw=true) | ![Clear ground and larger shrubs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/Shrubs.png?raw=true) |

Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyScenario lantern` passed at 590 × 1280 and [844 × 390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/ShrubsWide.png). Inspected arrival, inn approach and distant evening scenery. Occupancy was checked in code. Physical phone, WebGL and owner review of spacing remain open.
