## Delivery
- [x] 1. Verify licensing and reproducible import.
- [x] 2. Replace both spiders and check the warning and bounty.
- [x] 3. Capture phone views and check reduced motion.
- [x] 4. Owner review of spider appearance. Rejected as too realistic. Superseded by [soften-cave-spider](../2026-12-27-soften-cave-spider/tasks.md).

## Verification

- Base 6f314eb. [Source, CC0 and import command](https://github.com/mortenbroesby/beyond-the-hills/blob/6ee2148eaed4a92cce0f76995d065222b71b8a1d/README.md#art-and-sound-sources). Regeneration was byte-identical. Verified the index bounds, 17,931 vertices, 22,712 triangles and eight distinct foot positions within 0.05 of the floor.
- The packaged check failed on the old spiders. Built Unity 6000.3.31f1 with `ValleyBuild.Mac`. The two live spiders share one textured mesh. After a kill one remains and the bounty pays once.
- `-valleyScenario troll-cave` passed at [390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/6ee2148eaed4a92cce0f76995d065222b71b8a1d/captures/CaveSpider.png) and [844×390](https://github.com/mortenbroesby/beyond-the-hills/blob/6ee2148eaed4a92cce0f76995d065222b71b8a1d/captures/CaveSpiderWide.png). The second capture uses reduced motion. `-valleyScenario vault` passed at 390×844 with the [pool](https://github.com/mortenbroesby/beyond-the-hills/blob/6ee2148eaed4a92cce0f76995d065222b71b8a1d/captures/VenomPool.png). Combat simulation and audio are unchanged.
- Physical phone and WebGL untested.
