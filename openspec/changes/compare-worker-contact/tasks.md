- [x] 1. Capture the original packaged worker sequence, cancellation and swing. Index visible defects by frame and trace the final pose writer.
- [x] 2. Add independent contact checks with a deliberately displaced negative control. Verify matching job outcomes.
- [x] 3. Compare targeted two-arm IK and bounded gaze independently with baseline and Unity Animation Rigging. Check target loss, reassignments and reuse.
- [x] 4. Review matched player captures across four bearings, normal and close views, phone orientations, pause, reduced motion, a second body and Runa.
- [ ] 5. Compare matched Mac and Web costs and record regressions, unsupported cases and a recommendation. Review with the owner before any rollout.

- [x] 6. Isolate the full proof's frame 349 road check before rerunning step 1. On unchanged 9100e867 the 640×480 worker-motion journey captured frames 1–349 then failed with “Second route to the workshop” before the job could finish.
- [x] 7. Compare replacement pickup, release, hammer and saw motions against the same worker without corrections, then with corrections. Assess full-body timing separately from IK.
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

## Motion study 2 — fixed reach

Reproduction is in [the comparison design](design.md#reproducing-the-two-arm-comparison). The isolated Unity 6000.3.31f1 project restored Animation Rigging 1.4.1 and Burst 1.8.31. The cold initial asset refresh took 234.084 s on a shared machine. That includes all assets and does not establish package overhead. The 437-frame Mac run completed with 65 loaded samples and 365 construction evaluations, including refresh checks. The graph missed no reachable target by more than the diagnostic tolerance of 0.002. Directly transferring the first study's targets to rigid chains put at least one hand beyond reach by more than 0.001 in 29 carry and 199 construction evaluations. Worst wrist miss was 0.10758 before the stance settled. The original solver could extend the arm.

The next trial brought the plank closer, lowered the stance, shortened the backswing and allowed the shoulders to follow up to 10% of arm length. Out-of-reach evaluations fell to zero while carrying and five during entry into construction. At the trestle, all 335 logged rows (219 hammer and 116 saw) matched between Unity and the fixed-length analytical solver to the printed precision, including grip, tool distance, gaze, scale and ankle XZ. The cameras differed, so this is a pose comparison only. All four arm segments retained unit scale. Ankle Z changed by 0.0187 during setup. Saw stance stayed fixed. The five early misses and the 0.01681 plank penetration on Erik's mesh failed the visual target. Both problems warrant another pass. Setup and per-pose diagnostic timings include cold initialization and concurrent builds. Use a matched run before deciding about cost.

Runa's separate runa-stride (390×844) and fishing-hands (844×390) passed on the first Mac proof player. Inspected Stride14 and the rear and front fishing views. The pack and plait move with her torso. At bearing 3 foliage hides part of the rod. These checks do not establish parity on the package build.

## Motion study 3 — fitted support and approach

Replaced the shared palm offset with the projected depth of each fitted hand at bind time. Hold that cup through the carry and bend the elbows when approaching the bench. On the isolated graph build both Marta (844×390 bearing 3 close) and the substituted Erik mesh (390×844 bearing 1 close) reached all 65 carrying and 365 construction targets. Maximum wrist miss rounded to 0.00000. No sample exceeded the 0.001 reach threshold. Both retained unit arm scales in the settled work samples. The worst absolute distance of the supporting hand surface from the underside was 0.00236 for Marta and 0.00000 for Erik at printed precision. Both 640×480 recall runs with VALLEY_VERIFY_SUPPORT=1 passed, cancelling at 26 and depositing at 41. The approach no longer requested five unreachable poses.

Compared the graph with the fixed-length analytical solver in the same 844×390 build, bearing 3, close zoom. All 335 POSE rows and all 65 PLANK rows matched to printed precision. Of 37 corresponding PNGs, 25 were byte-identical. Decoding the other 12 to device RGB and comparing pixel pairs found nine with one changed pixel and three with two changed pixels (329,160 pixels per image). This supports continued comparison on cost rather than expecting visible gains from the graph on this job.

A normal 390×844 view at bearing 0 also passed. Inspected the wind-up and saw at 98 and 203. A fir covers the lower body at bearing 3, and the rising wall obscures Erik at bearing 1 during sawing. This is incomplete visual coverage. Review unobstructed views, other bearings, wrist motion, release and task changes before selection.

On the graph build Runa passed runa-stride (390×844) and fishing-hands (844×390). All 34 stride journey PNGs and all 19 fishing and equipment PNGs were byte-identical to their package-free controls. This verifies preservation of her existing motion in these journeys.

- [x] 9. Run matched one-worker and Building Rush measurements plus controlled active and inactive poses on both player targets. Record counts and measurement limitations for step 5.

The d692ab10 package-free Mac proof passed worker-contact with the corrected analytical solver (bearing 3, 844×390). Its 335 POSE rows, 65 PLANK rows and 37 PNGs matched the same analytical solver in the package-enabled proof.

## Timing harness check

The first Mac rotation (1280×720) completed all three sets of 437 job and 300 rush frames. Each job advanced 303 steps and each rush 299. Graph mode observed 410 evaluations on one builder and 2,077 across 15 rig instances during Building Rush. The independent single and 32-worker pose windows verified evaluation counts, including no solves while walking. Some chains already exist after scene setup. First-pose time includes only the remaining lazy setup, so do not equate it with cold initialization of the entire group. This first check overlapped other Unity compiles and cannot establish a performance budget.

## Mac timing on b1c0c8e0

Mac Performance, Intel Iris Plus Graphics 640, 1280×720. Three rotations finished with PROFILE done. Each cell gives median/p95 resident or controlled pose time in microseconds, then median/p95 whole frame in microseconds, median/p95 allocation sample in bytes and first pose in microseconds where available. Each value is the median of three run statistics. One and many carry timber, rest and walk are the corresponding unloaded controls for one and 32. The job and rush include all visible residents, including people who are doing unrelated work.

| Work | Original | Fitted | Graph |
|---|---|---|---|
| job | 221/6248 · 16843/26876 · 906/1058 · – | 257/5928 · 16677/20527 · 906/1058 · – | 414/5977 · 16698/25560 · 906/1058 · – |
| rush | 8379/24580 · 34085/84492 · 2874/3546 · – | 8172/23837 · 34072/89925 · 2874/3546 · – | 9300/24287 · 34086/69350 · 2874/4266 · – |
| one | 144/274 · 24953/33126 · 674/674 · 116 | 177/353 · 24738/34481 · 674/674 · 145 | 378/638 · 24800/33532 · 674/674 · 1872 |
| rest | 108/223 · 25391/33493 · 674/674 · 160 | 110/233 · 25437/34635 · 674/674 · 106 | 110/174 · 27038/34205 · 674/674 · 104 |
| many | 3058/4409 · 28531/37133 · 1914/1914 · 3314 | 3647/5805 · 26912/50757 · 1914/1914 · 4551 | 7599/11034 · 33419/49445 · 1914/1914 · 49422 |
| walk | 2178/2952 · 25655/33402 · 1914/1914 · 2157 | 2121/3109 · 26443/33098 · 1914/1914 · 1972 | 2194/3115 · 25885/33674 · 1914/1914 · 1894 |

The graph took roughly twice as long as fitted corrections in both active pose windows. Retained inactive chains made little difference to the walk sample. First pose includes remaining lazy construction and is especially expensive in the 32-person graph case. Concurrent compiles and variable whole-frame tails rule out firm device budgets. These timings precede the handoff study and do not measure its effect.

## Construction transitions and visual audit

For worker-contact set VALLEY_WORK_REACH, VALLEY_WORK_BODY, VALLEY_WORK_GAZE and VALLEY_WORK_HANDS to 1. Set VALLEY_WORK_BEARING to 0–3. Compare 844×390 at normal scale with 390×844 and VALLEY_WORK_CLOSE=1. Enable VALLEY_WORK_HANDOFF=1 for the approach and release treatment. Do not set VALLEY_WORK_FRAMES for these shots because it forces close zoom.

- The first handoff take passed all eight Mac journeys with 42 images, 65 loaded frames and 335 settled samples each. Bearing 0 shows both palms turning before the board appears in Work014–015. The two 844×390 takes at bearing 3 differed only in Work010, 012, 014, 080, 082 and 084. Contact and settled logs were identical. The recall again returned one plank at 41. The taller Erik fit completed the same job. Reject the first release. In the clear portrait at bearing 0 the hammer moves while both palms are open in Work080.
- Compare Work105 and Work203. At bearing 0 the hammer lift, bracing arm and bent knees read in silhouette. At bearing 1 the hammer is clear above the foundation but the finished wall hides the saw. At 2 the raised hammer overlaps the head in projection and roof timbers cross the saw. At 3 the blade is visible, but a fir hides part of the stance. These are actual player occlusions. They do not prove a joint or tool passed through a surface.
- Runa's portrait runa-stride Stride09 and Stride26 retain a readable stride, pack and braid. The red garment ends high on the shoulders. The side-on Forged hammer proof shows thin disconnected-looking red edges at the back. Keep the walking identity and review the garment separately. The fishing-hands Cast2 rod and float read clearly. The free hand hangs beside the skirt. The axe, hammer, hoe and pick equipment plates use the same held pose, so those plates check proportions only.
- Portrait boulders passed. In Swing00 the flint point reaches the rock, but the striking forearm appears elongated and the free hand sits near the torso. Swing12 and Swing24 show little help from the planted legs. Revisit reach, weight transfer and counterbalance on the sampled traveller path before changing tool scale. A projected image alone cannot establish the amount of bone stretch.

The next release stowed the hammer for four frames. DRAW records frame, progress in drawing the tool and the measured gap to the intended anchor, all in world units for distances. At frames 80–83 the grip origin sat at the belt anchor. At frame 84 the gap to the palm jumped to 0.07959 on Marta and 0.07346 on the second fit. Do not accept this draw. The leather grip was too low for the fixed-length arm. Compare taking the shaft 0.105 above the grip, below the collar at 0.139, then sliding down as the hammer rises.

At 844×390 the residents, living-village and saw-feed journeys passed. WorkFocus shows bystanders with arms down and similar upright poses. FieldLoad shows a readable wide sheaf held across the body. Keep that silhouette. The selection view FieldTurn1 is not evidence of sickle contact. Growth030 and Growth080 are too distant for grip judgement. Feed16 and Feed40 show the mill roof blocking much of the worker. Compare the open side before judging lever contact. The separate carry-fish journey captured Trout3 through Trout6, then failed CheckFishCarry at “Missing delivery”. The earlier package-enabled player without the handoff changes failed at the same check and produced four byte-identical images. The fish rests across both hands in the player views. Delivery remains unverified. Keep the final assertion.

Final Mac handoff take at 390×844, bearing 2, close. Worker-contact passed for Marta, second body (VALLEY_WORK_ERIK=1) and body-only control (hands and gaze off, reach retained). Each produced 65 loaded frames and 335 settled samples. Worker-recall again returned exactly one plank at 41. On all three deliveries DRAW measured 0.00000 at the belt in frames 80–83 and at the moving shaft contact in 84–89. Work080, 082, 084 and 090 show the open palms, return to belt, grasp and lift. The shaft ends at 0.193 above the origin, the leather grip at 0.045 and the collar starts at 0.139. The hand slides from 0.105 to zero with no mesh scaling. The test measures a palm landmark, not every finger. The board still transfers directly to the stack at the simulation event. It needs distinct set-down staging. This take has not been profiled or compared through the graph.

The open-side Feed08 and Feed56 show the worker reaching the sawmill control. Keep the two-hand feed pose for now. The far views cannot establish individual finger contact.

## Motion review

- Keep the existing identity, fitted walking cycle and independent traveller path for now. The square proof at 844×390 shows repeated straight arms and an upright neutral stance around the gathering. Vary weight shifts, resting elbows and gaze before adding more crowd gestures. A distant growth shot cannot show whether two people are making eye contact.
- In field-kit, Axe0 and Axe2 place the handle almost end-on at the front bearing. The axe head overlaps the body. Prioritise a readable diagonal swing and a balancing left arm. Pack0Bend and Pack2Bend show a narrow strip under the pack and a sharp edge on the bent skirt. Check the back and hem through the bend before touching the garment. These are review findings, not proposed replacements for the character art.
- In the 640×480 worker-contact replay with VALLEY_WORK_FRAMES enabled, compare Work195 to 196 and Work311 to 312. The tool changes immediately, including a jump from sawing to a raised hammer. A fixed grip cannot stage this exchange. Keep the bracing hand, bring the working hand down to a common exchange point and give the tools a visible resting place before considering a blended clip. Keep the current stage clock.
- [BuilderHammer and FrameSaw](../../../Assets/World/Workers.cs) retain their authored dimensions. Against nominal heights of 0.95 and 1.04, the hammer from butt to top is about a quarter of standing height, with a 0.026 leather diameter and a 0.126 head span. The saw blade is 0.39 long with a 0.03 thick vertical grip. No camera-specific scale or bone extension was used to close the grip. The new draw changes the point on the shaft.

## Web timing on b1c0c8e0

Web Performance in Chrome 159.0.8154.108 at 1280×720 on the same Iris Plus Graphics 640, ANGLE Metal. All three rotations completed. Each job advanced 303 steps, each rush 299. Graph runs measured 410 evaluations on one builder and 2,077 across 15 rig instances in the rush on every rotation. Same table units as Mac. Zero time samples are below the browser timer resolution. Do not rank sub-millisecond cases from these values.

| Work | Original | Fitted | Graph |
|---|---|---|---|
| job | 0/2000 · 17000/18000 · 590/670 · – | 0/2000 · 17000/18000 · 590/670 · – | 0/2000 · 17000/18000 · 590/670 · – |
| rush | 2000/3000 · 28000/121000 · 1938/2414 · – | 2000/3000 · 28000/123000 · 1938/2414 · – | 2000/3000 · 28000/116000 · 1938/2854 · – |
| one | 0/0 · 25000/26000 · 418/418 · 0 | 0/1000 · 25000/26000 · 418/418 · 0 | 0/1000 · 25000/27000 · 418/418 · 2000 |
| rest | 0/0 · 27000/36000 · 418/418 · 0 | 0/0 · 28000/36000 · 418/418 · 0 | 0/0 · 27000/35000 · 418/418 · 0 |
| many | 1000/2000 · 29000/32000 · 1410/1410 · 1000 | 1000/2000 · 28000/33000 · 1410/1410 · 1000 | 3000/4000 · 28000/35000 · 1410/1410 · 60000 |
| walk | 1000/1000 · 27000/31000 · 1410/1410 · 1000 | 1000/1000 · 28000/30000 · 1410/1410 · 1000 | 1000/1000 · 28000/35000 · 1410/1410 · 1000 |

## Recommendation

Reject adding the Unity graph for this fitted worker. Keep the existing fitted solver and use its corrected target placement for further proof work. The rendered hand and tool results agree. The controlled 32-carrier pose pass cost 3.65 ms fitted versus 7.60 ms graph on Mac and 1 versus 3 ms on Web. First graph pose with 32 carriers took 49–62 ms on Web. This is a stress case. A real rush did not keep 32 people solving every frame. Web median rush frame time was 28 ms in all modes with 116–123 ms p95. These runs cannot attribute a whole-game speedup to either solver. They also do not show a sustained allocation difference in the controlled poses.

The isolated development exports occupied about 552 MiB on Mac and 173 MiB on Web (disk usage including supporting files). These are not download sizes or incremental package costs. A matched package-free cold import and export size comparison is outstanding. Do not add a package, change Runa's sampled rig or promote a motion to ordinary builds without owner review. Fix staging at delivery and tool changes before revisiting solver choice.

## Reassignment and pause

Run worker-reassign and worker-still with the final handoff settings, bearing 0 at 390×844, close. Both passed in Mac Proof. Reassignment cancelled at 26, deposited at 41, checked the released targets twelve frames later and verified contact on the same model at 67. The still journey added three render-only frames at each of Work105 and Work203. Paused and resumed PNGs were byte-identical to their respective reference. The two reduced views were distinct, with hammer down on the peg and blade resting at the guide. The proof retained the existing geometric impact assertions. These checks cover model reuse on reassignment, not a transfer between characters.
