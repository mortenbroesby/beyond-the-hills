## Trial
- [x] 1. Prove missing cover in the baseline player and check discovery, occupancy, removal and recovery.
- [x] 2. Add a bounded highland presentation layer and inspect matched player frames.
- [x] 3. Check four bearings, near and village zooms, phone layouts and a walking clip.
- [x] 4. Compare matched Mac and Web costs and record verification and limitations.
- [x] 5. Obtain owner visual approval of the bounded highland trial. The owner approved the matched views and walk on 29 December 2026. Expansion remains outside this change.

ProofMac failed first with “Missing woodland edge beside the ridge” at 53521d83. After #466 and #467, ran `-valleyScenario grove-edge` at 1280×720, 390×844 and 844×390. Verified vertex positions after recovery, field marking, raising ground, road placement, adding and removing a tree, and the absence of the layer on River Meadow. Compared four camera bearings and two zooms with the same renderer toggled between frames. The first portrait crop missed the trees. The revised crop follows the stand. All 48 images decoded on the review page.

For the desktop walk set `VALLEY_WALK_FRAMES=1`. The proof positions Runa on previously surveyed terrain and supplies movement input for frames 018–178. The silent 20 fps clip lasts 8.05 seconds. Playback verified in Chrome. Physical phone acceptance remains open.

## Cost of the surveyed ridge

Measured the implementation of 8ce1e3c3 at 1280×720 on this Mac with Intel Iris Plus Graphics 640, Unity 6000.3.31f1. Run ValleyBuild.ProfileMac with player argument `-groveCost` or ValleyBuild.ProfileWeb with `?groveCost=1` on a loopback server and read the PROFILE lines in microseconds. The same 15,560 vertices and 7,780 triangles were present in each build.

Each draw phase uses a fixed morning view, 30 settling frames and 120 sampled frames. Only the renderer's object visibility changes. The final rows time 30 pairs of explicit refreshes in the same scene. A forced rebuild includes the scan. Values are median / 95th percentile in milliseconds.

| Measurement in order | Mac player | Chrome 159 WebGL |
| --- | ---: | ---: |
| Hidden | 16.69 / 33.51 | 19 / 21 |
| Visible | 16.67 / 33.53 | 19 / 21 |
| Visible | 16.86 / 33.42 | 22 / 24 |
| Hidden | 16.74 / 33.41 | 23 / 24 |
| Rescan unchanged ground | 1.97 / 2.10 | 9 / 16 |
| Force mesh rebuild | 9.40 / 9.97 | 13 / 20 |

The alternating order shows drift on Web without a consistent frame penalty for drawing. Hidden captures retain the mesh in memory. These numbers do not estimate load time, total memory, phone performance or live walking frame rate. A rebuild alone can exceed the 16.7 ms budget for 60 fps. Keep the trial bounded. Before widening the area, limit updates to changed ground and measure the editing path again.
