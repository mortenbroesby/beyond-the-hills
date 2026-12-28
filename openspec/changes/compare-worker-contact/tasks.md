- [x] 1. Capture the original packaged worker sequence, cancellation and swing. Index visible defects by frame and trace the final pose writer.
- [x] 2. Add independent contact checks with a deliberately displaced negative control. Verify matching job outcomes.
- [ ] 3. Compare targeted two-arm IK and bounded gaze independently with baseline and Unity Animation Rigging. Check target loss, reassignments and reuse.
- [ ] 4. Review matched player captures across four bearings, normal and close views, phone orientations, pause, reduced motion, a second body and Runa.
- [ ] 5. Compare matched Mac and Web costs and record regressions, unsupported cases and a recommendation. Review with the owner before any rollout.

- [x] 6. Isolate the full proof's frame 349 road check before rerunning step 1. On unchanged 9100e867 the 640×480 worker-motion journey captured frames 1–349 then failed with “Second route to the workshop” before the job could finish.
- [ ] 7. Compare replacement pickup, release, hammer and saw motions against the same worker without corrections, then with corrections. Assess full-body timing separately from IK.
- [ ] 8. Audit locomotion, idle and social gestures, carrying, farming, chopping, mining, fishing and other tool work for Runa and villagers. Record visible reasons to retain, correct or replace each family before widening implementation.

## Mac baseline on 9100e867 with proof isolation

Build ValleyBuild.ProofMac and run with VALLEY_WORK_FRAMES=1, -screen-fullscreen 0 -screen-width 640 -screen-height 480, a fresh -valleyProof folder and each -valleyScenario below. Captures are WorkNNN.png. Use these diagnostic runs for contact only. BakeMesh, logging and screenshots invalidate timings.

- worker-motion passed. The first 349 PNGs matched the unchanged pre-fix run byte for byte. The original road check interrupted that run. After isolation the worker finished with 437 frames. The full road journey still needs a separate replay.
- worker-contact passed. All 437 PNGs matched worker-motion byte for byte. Marta goes from empty hands to plank between 14 and 15 and straight to hammer between 79 and 80. The lift in 90–102 leaves the bracing arm extended. Inspect the saw at 200–300 and the hammer again at 349. The inbox obscures the head and raised hammer in some crops. Repeat gaze checks at a wider aspect.
- PLANK rows give frame, worker, task, then signed left palm, left finger, right palm and right finger distances in plank-local units. The highest dominant-bone vertex under the flat face measures deepest overlap, not total contact area. Across frames 15–79 maximum penetrations were 0.00600, 0.01861, 0.00906 and 0.01580 against 0.10 thickness. The synthetic displacement check shifted each palm by 0.10 each frame. ResidentRig feeds Fitted.Pose, which overwrites the arms and sends matrices via ApplySkin to MoveBones. All 46 render bones share one parent.
- worker-recall passed. Frames 1–26 matched normal delivery. Cancellation at 26 kept the plank on Marta through 40. Available stock changed from three to four on deposit at 41. This tests custody independently of the visible pose.

Full Mac proof on 666c63b2 at 1280×720 stopped in Foundations at the sawmill bounds assertion before the road sequence. Keep the assertion. Replay the existing independent settlement from frame 345 through the rejected second route with a dedicated road-loop entry point for step 6.

The isolated road-loop initially stopped on “Road test workshop” at 345. Use the same established Easy settlement as the simulation workshop fixture to place the building. At 1280×720 the focused Mac journey passed preview, cancellation, paving, restore, overlap, alternate bend, junction and duplicate route rejection. The player logged “VALLEY second workshop route rejected” before the pass. Frame 350 in the full proof starts a new settlement. The unrelated sawmill bounds failure remains open.

## Motion study 1

Use the Mac baseline instructions above. For worker-contact launch separate processes with VALLEY_WORK_BODY=1, VALLEY_WORK_HANDS=1 and VALLEY_WORK_GAZE=1 individually, then all three together. These controls are limited to proof journeys. VALLEY_VERIFY_SUPPORT=1 requires the closest supporting surface on each hand to fall within 0.005 of the underside (5% of the plank thickness). With the old pose it failed at frame 15 on the left hand. It passed with just the hand correction.

Each take produced 437 frames and passed the delivery, swing, saw, pause and completion assertions. The 65 loaded frames ran from 15 through 79. Body and gaze alone retained 0.01861 maximum sampled penetration. Hand alignment with the moving plank brought that to 0.00010 both alone and combined. With hands alone all 372 non-carry frames were byte-identical to baseline. Combined worker-recall passed with the same cancellation, deposit frames and stock. These distances concern Marta and the underside only. Repeat for other shapes and inspect the sides before choosing offsets.

The forward shift at 106 and the saw push at 200–206 are more visible. The left arm still looks stiff in the raised pose and the switch from hammer to saw at 194–197 is abrupt. The 640×480 inbox obscures the top of the wind-up. Keep this as a comparison. The first study still uses the original extending elbow solver and lacks pickup and release easing. No selection or adoption yet.
