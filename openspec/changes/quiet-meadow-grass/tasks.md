- [x] 1. Reproduce the dense dots on the current main build and identify the layer.
- [x] 2. Remove that layer while retaining clover and larger plants.
- [x] 3. Compare matching player views and record validation and outstanding device checks.

## Player comparison · 26 December 2026

Decision 27. The Mac player on 7965fec reproduced little white and yellow marks across open ground. The procedural flower pass in Meadow.shader was drawing them over the underlying painted grass. Removing that pass leaves the larger flower clumps, clover, blue flowers and shifting pools of light. These are native game captures.

| Before at 590 × 1280 | After at 590 × 1280 |
| --- | --- |
| ![Opening with scattered flower dots](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/Before.png?raw=true) | ![Opening with quieter grass](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/After.png?raw=true) |

Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyScenario lantern` passed before and after at 590 × 1280 and after at 844 × 390. Inspected arrival, the [inn threshold](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuietMeadow/Inn.png) and the wide evening view. No shader errors in build or player logs. Physical phone, WebGL and owner review remain open.
