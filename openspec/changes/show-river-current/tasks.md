## Order
- [x] 1. Check baseline shader, drainage direction and packaged views.
- [x] 2. Carry water detail and highlights downstream and vary the shoreline.
- [x] 3. Verify motion, both starts, fishing, crossing and recovery. Record limits.

## Verification

- Compared the packaged Mac river survey at 1280×720 with 000ec3df. The previous glints formed rows across the fork. An initial trial produced streaks at changes of heading. Keeping ripple scale constant removed that distortion.
- Captured 40 frames per reach at 16 fps on seed 9 using a temporary local camera sequence. Compared a central 82×62 pixel patch of water over ten frame pairs per reach at 1024×600. North (10,16) and outlet (10,−11) moved three pixels left and two up per frame. East (22,17) moved three left and zero to one down. All match the projected downstream direction. The first and fourth reduced-motion frames had zero mean grayscale difference. Removed capture code and rebuilt the standard proof player.
- The apparent edge varies by at most 0.24 tiles per side from the added shelf shading. The bed and simulation grid are unchanged. Coastal water shares the surface shading. GPU cost, Web and physical devices were not tested. Next check is motion clarity on the Web player.
- Passed `dotnet run --project Tests -c Release -- --reach`. Rebuilt with `ValleyBuild.ProofMac` and passed `-valleyScenario river` at 1280×720, 390×844 and 844×390 including both starts, bridge construction and restore. Passed `reeling`, `splines` and `recovery` at 1280×720 including foreign build rejection and same-build recovery.
