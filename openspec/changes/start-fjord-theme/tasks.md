- [x] 1. Check permitted, denied and muted opening states, handoff and asset packaging.
- [x] 2. Compose and listen to the revised title theme and check its mix and loop.
- [x] 3. Implement early playback, preference handoff and fallback.
- [x] 4. Verify the player, responsive layouts and browser controls. Record limitations.

## Verification

- Listened through the new 69.12 second piano and whistle theme. The encoded loop measured −22.98 LUFS, −9.54 dBTP and a −75 dBFS seam. Regenerating Loom, Tide and Embers preserved every decoded sample.
- `python3 Tools/test-web-assets.py --browser` passed with both Chrome autoplay policies, early enable, mute across reloads, missing asset rejection and cache upgrades.
- Local Unity Web build 803 packaged at 51,095,056 of 55,000,000 estimated startup bytes including the 750,543 byte recording. Chrome with autoplay allowed advanced from 1.98 to 3.41 seconds without input through the menu check at full volume.
- `node Tools/opening-web.cjs` passed on that package. Opening About before Play started the theme, village entry stopped it, and save recovery and replacement passed. Inspected 390×844, 844×390 and 1280×720 captures. Chrome touch emulation does not cover physical iPhone Safari or its volume controls.
- Review follow-up compiled the Web player assembly with VALLEY_PROFILE via Unity Roslyn. Tested the WebGL bridge and both browser policies for benchmark handoff without preference changes. No full performance run.
