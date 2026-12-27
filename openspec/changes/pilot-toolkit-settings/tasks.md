The comparison commands below apply to the pilot at `f99a2c8`. Follow [the adoption study](../adopt-grouped-interface/tasks.md) for subsequent work.

- [x] 1. Characterize existing title Settings, choose a reversible pilot and verify the ordinary path.
- [x] 2. Implement a retained title Settings view with the same actions, safe area and refined visual grouping.
- [x] 3. Exercise desktop and touch input, preference lifetime, navigation and responsive layout in both modes.
- [x] 4. Record paired frame results, maintenance tradeoffs, captures and adoption decision. Run cumulative checks.

## Recommendation

The owner approved this candidate on 21 December 2026 and requested the same direction across the interface in batches. This comparison build remains isolated until the follow-up adoption. The grouped version aligns option names, makes the whole row clickable and separates Audio, Controls and Village. The original also accepts a click anywhere on a row. The revised frame occupies more vertical space and stretches some timber details. The landscape phone capture still has small text and roughly 32 CSS-pixel rows. Try a two-column layout for short screens before considering wider use.

This pilot alone does not justify moving every screen to UI Toolkit. The retained layout eliminates per-row coordinates and can reuse the same row and button construction. It also adds a document, theme, font handling, atlas crops, scaling and lifecycle code. The comparison file is about 300 lines including selection and measurement. The original preferences function is about 40 lines and borrows the shared dialog shell. Before a second screen, move the shared styles out of C# and check whether the next panel actually becomes simpler.

The existing Unity UI Elements module was already enabled. No new package, license or import step. The ordinary build excludes the trial by compilation. Revert the trial build methods, screen hooks and trial files to retire it. The game still uses its existing input system and localization remains a separate decision.

## Player captures

| Current | UI Toolkit candidate |
| --- | --- |
| ![Current portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SettingsTrial/original-phone.png?raw=true) | ![Candidate portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SettingsTrial/toolkit-phone.png?raw=true) |
| ![Current desktop](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SettingsTrial/original-desktop.png?raw=true) | ![Candidate desktop](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SettingsTrial/toolkit-desktop.png?raw=true) |

Also inspected [320 × 640](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SettingsTrial/toolkit-desktop-resized.png) and [844 × 390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SettingsTrial/toolkit-phone-resized.png) after changing all options. These are Chrome captures of the actual WebGL build at `a160f95`. The development watermark identifies the trial.

## Reproduce

From the repository root with U set to the Unity 6000.3.31f1 executable, Chrome and playwright-core 1.66.1 resolvable by Node, use an empty D for logs and captures. The Mac capture mode opens title Settings itself. The Web trial uses a clean browser context per run. Stop the loopback server after testing.

```sh
Tools/unity-batch.sh "$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod ValleyBuild.SettingsMac -logFile "$D/mac-build.log"
for mode in toolkit original; do
  for size in 390x844 1280x720; do
    out="$D/$mode-$size"
    Tools/unity-batch.sh "Builds/SettingsMac/Valley.app/Contents/MacOS/Beyond the Hills" -screen-fullscreen 0 -screen-width "${size%x*}" -screen-height "${size#*x}" -settingsCapture "$out.png" "$mode" -logFile "$out.log"
  done
done
Tools/unity-batch.sh "$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget WebGL -executeMethod ValleyBuild.SettingsWeb -logFile "$D/web-build.log"
python3 -m http.server 8819 --bind 127.0.0.1 --directory Builds/SettingsWeb
# In another terminal
node Tools/settings-web.cjs
```

Open `http://127.0.0.1:8819/?ui=toolkit` for the candidate or `?ui=original` for the control. Choose Settings from the title. In-valley Settings always uses the existing controls.

## Results

Discard 30 frames after entering Settings. Each cell gives median / p95 milliseconds over the following 120 idle frames, measured in the same development binary per platform. Both modes use the same frame cap and different visual layouts. These short runs cannot establish a CPU, memory or input latency improvement.

| Player | Current | Candidate |
| --- | ---: | ---: |
| Mac 1280 × 720 | 16.66 / 17.53 | 16.68 / 17.01 |
| Mac 390 × 844 | 16.67 / 16.79 | 16.66 / 17.48 |
| Chrome desktop | 17 / 18 | 17 / 18 |
| Chrome touch emulation | 17 / 18 | 17 / 18 |

Both versions passed all five row changes, roadmap round trip, Back, close, reopen and reload on Chrome desktop and emulated phone. The four saved settings survived reload and automatic building reverted to its default. Escape passed on desktop. Resize checks were visual. No physical phone, Safari, controller or screen-reader assessment.

The Release simulation suite passed. After integrating the garden and map updates from `6221caa`, the ordinary ValleyBuild.Mac player passed both `-valleyProof` layouts and emitted no trial markers. The paired captures predate these two changes. Also ran `node --check Tools/settings-web.cjs`, `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`.
