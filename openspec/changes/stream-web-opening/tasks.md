## 1. Web opening
- [x] 1.1 Exercise input before Unity, save precedence, handoff and recovery.
- [x] 1.2 Implement responsive early actions and Unity-owned entry.
- [x] 1.3 Split large artwork and include it on both packaging routes.
- [x] 1.4 Validate exported game size, views, recovery, controls and remaining risks.
- [x] 1.5 Verify direct replacement and cancellation of a queued role and difficulty.

## Verification

- The opening test failed on the old loader at About & roadmap. `node Tools/recover-web.cjs` now passes chapter selection, changing an early choice, failure on return, one automatic retry, a manual retry, the stall timer, portrait and landscape, plus queued input after startup.
- The initial numbered Web export used Unity 6000.3.31f1 and `ValleyBuild.Web`. With `Tools/opening-web.cjs` the real player accepted a village while data was held, showed the planner, intercepted a new Runa start after reload and resumed the prior village through Continue after cancellation. No research or arrivals sheets were requested. Inspected phone portrait, short landscape and desktop layouts.
- Gzip level 6 on the initial Web export reduced Web.data from 89,206,083 bytes on v1.0.352 to 41,528,948 bytes. At 40 Mbps and 60 ms Chrome emulation, Play opened the choices after 1.17 s and the overlay cleared after 18.12 s on the Runa route. Single Mac runs with different revisions. The engine, controls and ground detail still cost additional bytes. The aspirational 35 MB playable target remains open.
- Both publishers use `Tools/package-web.sh`. Tested a historical file set and an export with ten hashed files. An absent sheet failed packaging and stale artwork was excluded. Refresh the installed fallback helper before switching away from cloud.
- Check physical iOS Safari, storage pressure and repeat visits across published versions separately. No manual release.
- In Chrome touch emulation at 390×844 and 844×390 the stick base stayed at the lower left through rest, steering and release on a solo start and after switching from a staffed village. Nearby harvest and resident controls stayed grouped at the dock.
- Repeated the packaged test after integrating main through #341 and embedding the complete guide (6628c239). At the same limit Play opened the setup after 0.92 s, Web.data ended at 14.17 s, the overlay cleared at 18.35 s and the last ground image arrived at 18.64 s. The four Unity responses totaled 50.93 MB versus 98.68 MB in the reference. All observed subresources through solo play totaled 63.24 MB. The saved village check passed. Headless Chrome reported a shutdown watchdog after assertions and captures on this Mac, including on the run with crash reporting disabled. No physical device or field timing claim.
- After review, the old player stayed outside the world after confirmation. In the 89947b16 Web export, `node Tools/opening-web.cjs` reached all assertions. At 390×844, cancelling Runa · Easy left ordinary setup on Normal and Continue restored the staffed planner. Confirming on the next visit opened solo play directly. The four compressed Unity responses totaled 50.94 MB. The integrated template also opened Around the square from the updated manuscript with the engine held back.
