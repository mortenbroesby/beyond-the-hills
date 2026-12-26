- [x] 1. Check the old frontier and implement the hard mask for terrain, upright artwork and weather.
- [x] 2. Compare actual player pixels in both orientations and verify discovery and camera regression checks.
- [x] 3. Update visual references and validate scope. Confirm the web preview.

- [x] 4. Replace the hard cutoff with bounded mist after owner feedback. Check for intermediate tones and pure black beyond.
- [x] 5. Compare a wider, finer bank. The owner rejected the streaked preview.
- [ ] 6. Restore the original fog and substitute black only for the distant ridge layer.
- [ ] 7. Refresh daylight, wide and night evidence and verify browser rendering.

## Original hard edge evidence

Unity 6000.3.31f1, `ValleyBuild.Mac`, scenarios `dialogs`, `daylight` and `seasons` at 390×844 and 844×390. Repeated seasons at 3600×320 to include unseen ground during snowfall. The full `-valleyProof` run checks bearings, known cells and restoration.

Compare [day](../../../captures/Discovery/Day.png), [wide](../../../captures/Discovery/Wide.png) and [night](../../../captures/Discovery/Night.png). With pixel coordinates from the top left and exclusive right and bottom bounds, the night rectangle (10,90)–(140,285) went from 0 to 25,350 pure black pixels out of 25,350. Day (10,144)–(90,210) matched all 5,280 pixels. In FirstSnow and StillSnow the unknown rectangle (700,90)–(780,200) matched all 8,800 pixels. Keep physical phone review open.

The full Mac proof passed. Chrome WebGL at 390×844 and 844×390 showed solid black around the revealed ground at wide zoom. The temporary tunnel served the same WebAssembly bytes as the local build.
