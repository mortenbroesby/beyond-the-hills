## 1. Player and rendering
- [x] 1.1 Capture the old stop and add a repeatable player view.
- [x] 1.2 Replace stop and workshop blocks with a shared effect.
## 2. Verification
- [x] 2.1 Check motion, stillness, bearings, stop lifecycle and hot work. Record evidence and limits.

Unity 6000.3.31f1, ValleyBuild.Mac. Ran the standalone player with `-valleyScenario` for `camp-flames` and `dock` at 390×844, plus `interior-work` and `bread-shift` at 844×390. All passed. Checked [daylight, night and motion](../../../art-direction.md) and all bearings. The clip pairs matching crops from two runs at 20 fps. The 40 Fire frames were distinct. Comparing Still48–51 with `cmp` gave identical frames across zero delta and reduced motion. The dock run covers temporary camp, shelter and village. Reviewed the cold preview and removal paths in code.

Physical phone and WebGL rendering remain unverified. Check spark readability and frame cost there before deciding whether to tune further.

## 3. Calm the outdoor fire
- [x] 3.1 Expose the ember bed, lower the flames and soften outdoor light and sparks.
- [x] 3.2 Compare player captures, verify stillness and check the workshop boundary.

Repeated `camp-flames`, `dock` and `interior-work` on Mac at the sizes above. All passed. Coals remain visible at four bearings and at normal zoom. All 40 moving frames were distinct. The four stills matched each other and the bakery frame matched the previous build byte for byte. The updated clip compares the first animated fire on the left with the quieter fire on the right. Device and WebGL checks remain open.
