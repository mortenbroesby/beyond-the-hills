## 1. Fishing

- [x] 1.1 Cover passive time, active hits, miss, cancellation, restore and delivery.
- [x] 1.2 Implement optional reeling and save validation.
- [x] 1.3 Add anchored personal controls and timing feedback.
- [x] 1.4 Verify touch and mouse player paths, regressions and evidence.

## Verification

- Release simulation and focused `--banks` passed. A first cast waits 160 ticks without input or after a miss. Timed pulls finish within 120 ticks. Verified one catch, one skill gain, delivery and cancelled work.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, `-valleyScenario reeling` passed with touch controls at [390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Reeling/Portrait.png), [844×390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Reeling/Landscape.png), 568×320 and with mouse layout at 1280×800. Started via Play, paused on a hit, restored after a hit, stopped a village cast and left another alone. Reel and Stop measured at least 44 pixels, right of the stick and above village slots. Inspected full frames on both sides of founding and after delivery.
- Ran strict OpenSpec validation and coverage. These are Mac player checks using native action submission. Physical phone and WebGL testing remain open. Next tuning question is the window width at higher simulation speeds.
