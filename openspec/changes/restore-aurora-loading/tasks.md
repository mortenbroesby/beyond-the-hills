- [x] 1. Reproduce duplicate navigation with delayed data.
- [x] 2. Restore animated loading and remove browser navigation and queued choices.
- [x] 3. Check responsive and reduced motion layouts, audio, retry, new and returning play.

## Verification

- Before implementation `node Tools/recover-web.cjs` detected four navigation panels when none were expected. It now passes delayed progress, active aurora, reduced motion, retry and handoff. `python3 Tools/test-web-assets.py --browser` passed both Chrome autoplay policies, cache and export checks.
- Built local Unity Web 806 and packaged with `Tools/package-web.sh`. Estimated startup 51,305,082 of 55,000,000 bytes. Chrome touch emulation with `node Tools/opening-web.cjs` passed delayed data, title music into the ready menu, Easy village entry, deferred artwork, save protection, cancel, Continue and confirmed replacement as Runa.
- Checked opening.png at 390×844, wide.png at 844×390 and desktop.png at 1280×720. The panel sits below the bridge or at the lower left in short landscape, clear of the traveller. Play and Continue appear only on the daylight menu. The Runa capture retains the lower-left joystick. Also inspected the template at 320×568 and 568×320.
- `node Tools/title-music.cjs` passed blocked audio, unlock, mute across reload, re-enable and distinct gameplay starts (Across the Footbridge then Snowmelt). Physical Safari and native players were not tested.

## Lantern light
- [x] Align the warm halo and rising motes with both paintings and the tall crop.
- [x] Check rotation, static reduced motion, retry and handoff, and inspect phone and desktop views.

Chrome, 31 December 2026. The new check first failed without a lamp. A first pass missed the desktop flame because the footer reduced the measured height. A full-size layer now keeps the centre within one CSS pixel during rotation. Inspected both paintings in the delayed Web template at 390×844, 844×390, 1280×720, 320×568, 768×1024 and 430×932. The indicator, version and speaker stay clear. No gameplay joystick appears while loading.

`node Tools/recover-web.cjs` passed alignment, reduced motion, retry and simulated handoff. After building Tools/WebCache, `python3 Tools/test-web-assets.py --browser` passed export, audio and cache checks. No new Unity build or physical Safari run.

## Softer lantern
- [x] Compare the original, first pass and revised lamp at peak brightness and recheck rotation and reduced motion.

Inspected the original, #645 and revised Chrome renders at the bright 81% flicker keyframe. The frame remains visible in portrait and wide views. Checked 390×844, 844×390, 1280×720, 320×568, 768×1024 and 430×932. The new halo is 14% smaller across with roughly 40% less opacity. The lamp and rising lights keep their origin. No changes to the rest of the loader.

`node Tools/recover-web.cjs` passed alignment, reduced motion and retry. The temporary comparison also showed zero active animations under reduced motion. No physical phone or fresh Unity build.

## Scattered fireflies
- [x] Check the distribution and movement in both crops, reduced motion and startup recovery.

Chrome startup recovery passed with both banks in view at six sizes, including rotation. Inspected 390×844, 844×390 and 1280×720. The comparison showed staggered light levels in motion and zero running animations under reduced motion. The existing lamp, controls and startup behaviour are unchanged. Physical Safari and a fresh Unity export remain untested.

- [x] Verify that only the halo flickers at the lamp and the separate bank fireflies remain.

Chrome recovery now asserts that flicker is the sole animation at the lamp while independent fireflies wander. Verified the preview in both phone orientations and on desktop, with no animations in reduced motion.

## Continuous phone sky
- [x] Reproduce the moving cut with the real painting and add a browser regression check.
- [x] Feather the aurora, inspect tall phone, landscape and desktop, and check rotation, reduced motion and retry.

Chrome, 390×844, 3× pixel density. The bright sweep cut horizontally through the aurora at 30% of the viewport. The animated mask now ends at 28.5%. The regression in `node Tools/recover-web.cjs` failed on the old loader and passed three times with the fix, including interrupted loads and retry. Compared both extremes on the real portrait art, allowing two levels of channel rounding.

Reviewed the current stylesheet with the local WebGL 1.0.99993 export at 390×844, 430×932, 320×568, 844×390 and 1280×720, rotating back to portrait and checking reduced motion. The sky is continuous, the music button stays at the upper safe edge and progress and version remain grouped along the bottom. The daylight menu appeared after releasing the download. No joystick on this screen. Physical iOS and Safari untested.
