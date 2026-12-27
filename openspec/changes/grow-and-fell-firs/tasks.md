## 1. Managed firs
- [x] 1.1 Characterise the current cut and growth in the packaged player.
- [x] 1.2 Add four shared growth forms and a bounded fall with reduced motion.
- [x] 1.3 Run simulation and player checks and compare growth and felling captures.
- [ ] 1.4 Owner visual review.

## Evidence

Decisions 19, 22, 26 and 27. The original grove scaled adult trees continuously. The new Mac check initially failed with `Missing fall on final axe strike` after confirming the resident had the log.

- `dotnet run --project Tests -c Release` passed, including interrupted chopping, planting and forestry.
- [Packaged Mac check](../../../Assets/Play/Proof/PlayerProof.cs) passed with `ValleyBuild.Mac` and `-valleyProof` on macOS. It covers a mid-chop restore, a single fall, a paused pose, removal, delivery and regrowth. The woodcutter check also switches on reduced motion during a fall.
- For [the cut](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirCut.gif), set `VALLEY_FIR_FRAMES=1` on the [Mac proof](../../../README.md#build-and-check) and play the numbered FirCut frames at 20 fps. [Growth](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirGrowth.gif) samples the same replanted fir every 15 seconds of valley time, shown here at one second per stage.

Web and phone playback remain untested. Does the seedling read clearly at the normal playing distance?
