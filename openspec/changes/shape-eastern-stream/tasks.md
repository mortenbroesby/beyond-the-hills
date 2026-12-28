## Order
- [x] 1. Check both arms and add a regression for the real channel widths.
- [x] 2. Shape the tributary and differentiate its rocky runs from the main river.
- [x] 3. Check both starts, motion, banks, fishing, crossings and recovery. Record limits.

## Verification

- The new width regression failed against the former course. After changing the bed, `dotnet run --project Tests -c Release -- --reach` and the complete Release simulation suite passed. The run at (43,9) spans 2.52 tiles and the pool at (29,19) spans 3.5. The junction tapers from the existing 4.74 tile bed.
- On a packaged Mac player, compared broad ripples, fine outlines and softer moving reflections. Kept the last variant to avoid visible loops and white specks. Captured 40 frames per reach at 16 fps with a temporary local camera sequence. Tracked central water patches after subtracting their temporal mean. All ten sample pairs per location moved downstream at (10,16), (43,9) and (16,12). First and fourth reduced-motion frames had zero mean grayscale difference. Removed the diagnostic sequence before the standard build.
- The faster water uses constriction and current, with no change to terrain height or water supply. A local three-way merge preview was clean for both shared rendering files in the hillside trial. The trial is separate and has not been played together with this change. Check elevation and eddies together after that work lands.
- Standard `ValleyBuild.ProofMac` passed `river` at 1280×720, 390×844 and 844×390 and `reeling`, `splines` and `recovery` at 1280×720. Inspected both starts, fork, crossing, upper bend and eastern edge. Recovery rejected a foreign build and restored the current save. Physical devices and GPU cost untested.
