## Work
- [x] 1. Apply shared pacing, update forecasts and verify timing boundaries.
- [x] 2. Ease the cart, bound hurried footfalls and check the actual player.
- [x] 3. Align the manual, active Meadow expectations and historical baseline notes.
- [x] 4. Correct fixed-tick capture intervals and check current guide timings.

## Player evidence

Chrome via Playwright at 960×600, ordinary WebGL builds at 1×. On River Meadow, call the cart from Runa’s start, choose “I’ll build” and switch to Village. From the choice to “Hall ready” took about 8 seconds on 1.0.699 and 11.9 seconds on the local pacing build. The cart slowed to a stop before unloading. Starting directly in Village, the 40% Turf cottage finished after about 30 seconds, previously about 21. Checked pause, resume and 3× from the clock. See [PR 687](https://github.com/mortenbroesby/beyond-the-hills/pull/687) for clips.

The local build covers movement and timing. Later guide text and fixed capture changes were reviewed separately. No local simulation runs, scripted capture scenarios or physical phone checks.
