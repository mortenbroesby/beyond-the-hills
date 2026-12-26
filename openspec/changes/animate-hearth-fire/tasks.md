## 1. Player and rendering
- [x] 1.1 Capture the old stop and add a repeatable player view.
- [x] 1.2 Replace stop and workshop blocks with a shared effect.
## 2. Verification
- [x] 2.1 Check motion, stillness, bearings, stop lifecycle and hot work. Record evidence and limits.

Unity 6000.3.31f1, ValleyBuild.Mac. Ran the standalone player with `-valleyScenario` for `camp-flames` and `dock` at 390×844, plus `interior-work` and `bread-shift` at 844×390. All passed. Checked [daylight, night and motion](../../../art-direction.md) and all bearings. The clip pairs matching crops from two runs at 20 fps. The 40 Fire frames were distinct. Comparing Still48–51 with `cmp` gave identical frames across zero delta and reduced motion. The dock run covers temporary camp, shelter and village. Reviewed the cold preview and removal paths in code.

Physical phone and WebGL rendering remain unverified. Check spark readability and frame cost there before deciding whether to tune further.

## 3. Calm the outdoor fire
- [ ] 3.1 Expose the ember bed, lower the flames and soften outdoor light and sparks.
- [ ] 3.2 Compare player captures, verify stillness and check the workshop boundary.
