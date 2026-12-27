- [x] 1. Cover the corner action and setup choices in the player checks.
- [x] 2. Render the Satin controls and implement loading, title and setup presentation.
- [x] 3. Check responsive layouts, audio, both starts, Back and recovery.

## Evidence

- The original loading link failed the speaker action label check. `python3 Tools/test-web-assets.py --browser` now passes both Chrome policies and the top-right 44 CSS pixel target check. Two `node Tools/satin-menu.cjs` renders matched byte for byte.
- Local Unity Web 807 packaged at 51,835,399 of 55,000,000 startup bytes. `node Tools/title-music.cjs` passed unlock, mute, reload, re-enable and distinct shuffled openers. `node Tools/opening-web.cjs` passed a fresh Easy village, Continue, Back from setup and a confirmed Runa replacement.
- Inspected loading, title and journey at 390×844, 844×390 and 1280×720 in Chrome touch emulation. The speaker stays anchored to the upper-right inset. Normal and Easy show a check and 50% or 75%. Both illustrated starts fit. The wide panel leaves the traveller clear. The Runa capture retains its lower-left joystick.
- Unity 6000.3.31f1 ValleyBuild.ProofMac passed satin-menu at all three sizes. Checked Fresh and Journey captures for native Quit, version, title placement and the two starts. Physical phone and manual native pointer input remain untested.
