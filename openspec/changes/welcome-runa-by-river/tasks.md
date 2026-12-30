## 1. First journey
- [x] 1.1 Stage the live arrival, skip and reduced motion handoff.
- [x] 1.2 Present Signe's letter, reply and optional missions using real state.
- [x] 1.3 Trial six practice games. Retired after feedback.
- [ ] 1.4 Verify in the packaged player, including bypass, input, recovery and both aspect ratios.
## 2. World detail
- [ ] 2.1 Review boat landing, bird delivery and enclosures in motion.
- [ ] 2.2 Connect discoveries, mill and inn to follow-up letters and test the full day on phone.

## Player evidence

- Packaged Mac river-opening passed at 390×844 and 1280×720. The first portrait view clipped the boat. Widened the close shot and inspected the skiff, delivery, wax seal, note, sketch, mission rows and game choices again. The 21-second manual PlayableGraph drives Unity Splines on the real map. A cut takes Runa from the skiff to the bank.
- Read Signe's note and unfold her sketch without accepting or moving. Talk at the post to reply. The hand-drawn bearing uses the actual cabin, chest or ruins for this valley. No second quest store. Existing letters still use the journal after the first delivery.
- Played all six practice rounds using actual UI Toolkit actions. No free inventory or requirements for ordinary jobs. Use the separate work buttons for chopping, fire placement and grilling. Go fishing uses the normal cast. The original simulation test suite passed locally.
- First cut only. Visual acceptance of the new skiff and courier, physical phone play and the longer discovery arc remain open. No manual deployment.

## 3. Second cut
- [x] 3.1 Stage the landing, wake and visible letter delivery. Inspect moving shots at both framings.
- [x] 3.2 Remove the practice menu. Connect the actual fishing game to supper.
- [x] 3.3 Recheck the integrated arrival, ordinary play, skips and recovery.
- [x] 3.4 Invite Runa to Lantern Night. Gather guests and light the courtyard together.
- [x] 3.5 Check missing invitations, a missed cue, leaving, completion, reload and closing.
- [x] 3.6 Preview painted memories with music. Seat Runa aboard the live skiff, stand her up and review the transition.

Second cut. The owner selected the seated skiff, Signe at the bank and Lantern Night. Removed the courier and standalone practice. Mac river-opening and lantern-night passed at 390×844 and 1280×720, covering a real reel, leaving and rejoining, a missed cue, all lights and recovery. The simulation suite passed including next-day reset. Reviewed the painted concept dissolved over a new 20 Hz Mac capture. The owner approved The Red Ribbon for integration. The story pass still needs in-player checks.
- [x] 3.7 Integrate the approved paintings, camera sweeps, text and cue. Verify bypass and timing.

The Red Ribbon uses original painted art and an instrumental Sound cue. No external recording. Mac river-opening passed at 390×844 and 1280×720 with readable subject crops, a 37.1-second handoff, immediate skip, actual catch and ordinary resume. Mac lantern-night passed at both sizes. Hardware phone review remains open.

## 4. Landing alongside
- [x] 4.1 Check the approach and side exit on both maps in the packaged player.
- [x] 4.2 Review the weight shift and step at phone and desktop sizes and recheck Skip and delivery.

The original ProofMac skiff-flat failed with “Bow points at Signe”. After fitting the glide to the bank, skiff-flat at 960×540 and skiff-hills at 390×844 passed the heading, crossing and dry handoff checks. Reviewed both 131-frame sequences at 20 Hz. River-opening passed at 390×844 and 1280×720 including skip, letter, fishing and resume. Phone framing was captured on Mac. Physical phone and WebGL were not retested for this change.

## 5. Shore dissolve
- [x] 5.1 Replace the disembarkation animation and verify only the seated and standing positions are used.
- [x] 5.2 Check the blend, Skip, cleanup and letter handoff in portrait and widescreen.

ProofMac reproduced the earlier rise on skiff-flat. The replacement passed 131-frame pose checks in River Meadow (960×540, 844×390) and Grassy Highlands (390×844). Reviewed both sides of the one-second dissolve and the midpoint. The camera holds the shoreline and Skip remains at the upper right. River-opening passed at 390×844 and 1280×720 including Skip during the blend, texture release, camera restoration and normal letter delivery. Mac only. Physical phones and WebGL not rerun for this cut.

## 6. Phone framing
- [x] 6.1 Bundle the original Web artwork, check startup cost and frame the paintings for phone screens.
- [x] 6.2 Separate painted and live skiffs without changing the later shore dissolve.
- [x] 6.3 Review portrait, short landscape and desktop player evidence, skip and delivery. Record Web verification limits.

The Web importer previously capped the four-panel sheet at 512 pixels. The packaged Web player now contains the 1672 × 941 original. With the new portrait framing the opening crop spans about 305 source pixels at 393 × 852. Chrome touch emulation at 3× device scale confirmed a detailed first frame, no separate RedRibbon request, no page or player errors and a working Skip back to Runa with the journal notice and lower-left stick.

ValleyBuild.Web and Tools/web-assets.py measured 66,335,231 of 80,000,000 startup bytes. The local comparison build with deferred art measured 61,170,364. The difference includes minor code changes. Physical iOS Safari and connection-specific performance remain untested.

ValleyBuild.ProofMac river-opening passed at 390 × 844, 844 × 390 and 1280 × 720, including Skip and normal delivery. Reviewed the painted subjects, two-line captions clear of the seal and ribbon, upper-right Skip and fade. The inactive HUD stays hidden until handoff. These player checks preceded the independent Village Hall merge.

## 7. Portrait paintings
- [x] 7.1 Prepare the four full-height compositions from the approved artwork.
- [x] 7.2 Select the framing at draw time and keep Skip, captions, dissolves and cleanup intact.
- [x] 7.3 Check phone, rotation, landscape, desktop, handoff and packaged Web cost. Record evidence and limits.

ValleyBuild.ProofMac river-opening passed at 393 × 847, 360 × 800, 844 × 390 and 1280 × 720. Checked edge-to-edge portrait paintings, upper-right Skip, lower captions, the original wide art and the ordinary letter handoff. The Mac window capped a requested 852 height at 847.

ValleyBuild.Web and Tools/web-assets.py measured 72,301,288 of 80,000,000 startup bytes before the independent field-clock merge. Chrome touch emulation at 393 × 852, 2× scale, rotated to 852 × 393 during the first dissolve and back to the upright ribbon. No story restart, extra painting request or browser error. Skip returned to the lower-left stick and journal notice. Physical phone and Safari remain untested.

## 8. Quiet Skip
- [x] 8.1 Check hidden, reveal, timeout and fresh activation.
- [x] 8.2 Integrate Skip with the captions while retaining Escape and normal handoff.
- [x] 8.3 Inspect packaged portrait, short landscape and desktop views. Record limits.

ValleyBuild.ProofMac river-opening first failed at “Skip before interaction”. With the new control the same scenario passed on Mac at 390 × 844, 844 × 390 and 1280 × 720, including the hidden press, tap release, timeout, mouse reveal, actual button submission, dissolve interruption and full arrival. The meadow scenario passed through village founding. The river captures showed bands behind Skip on bright water, prompting a smooth corner fade. The player proof supplies input states and submits UI Toolkit controls. Physical input, Safari and WebGL were not exercised.

Repeated river-opening after smoothing the corner shadow. All three passed. Compare [watching](../../../captures/QuietIntro/phone-Valley.jpg) and [after a tap](../../../captures/QuietIntro/phone-Ribbon.jpg) at 390 × 844, [short landscape](../../../captures/QuietIntro/wide-Skiff.jpg) at 844 × 390 and [desktop](../../../captures/QuietIntro/desk-Skiff.jpg) at 1280 × 720. The label stays inside the upper right, clear of captions. The normal lower-left stick returns after Skip.

## 9. Land alone
- [x] 9.1 Check dry playable spawn, optional mail and recovery.
- [x] 9.2 Replace staged meeting with a continuous camera release and docked skiff.
- [x] 9.3 Check gameplay handoff, both landscapes and phone and desktop framing.
- [x] 9.4 Verify first camp preview, fire, fishing, cooking and founding from the bank.

The shore assertion first failed at the old inland position. Focused Release InnEveningChecks, HillsideChecks and InvitationChecks passed on the western bank. The Mac river-opening jump caught a skiff still upstream on seeking over the dissolve. After settling it on the crossing tick, river-opening passed at 390 × 844 and 1280 × 720, including journal, fishing, instant movement, save, Skip and reduced motion. The mail journey passed. Both 131-frame skiff runs passed at 844 × 390 flat and 390 × 844 hills. Compare [docked](../../../captures/SoloLanding/Docked.jpg), [ashore](../../../captures/SoloLanding/Ashore.jpg), [flat](../../../captures/SoloLanding/Flat.jpg), [playable phone](../../../captures/SoloLanding/Phone.jpg) and [desktop](../../../captures/SoloLanding/Desktop.jpg). The skiff is scenery during solo play and clears for a nearby bridge. There is a seated-to-standing dissolve, no disembarkation animation. WebGL and physical devices were not exercised.

Mac meadow failed on Light fire at the waterline. The nearest valid alternative now keeps the camp gate close to Runa. The 390 × 844 rerun passed the full journey through cooking, visiting Signe, packing up, settlement and the replacement journey. Players still confirm placement.

The [six scenes of The Village We Drew](../tell-the-river-promise/tasks.md) supersedes the earlier four-shot timing and paintings.

## Fade from black into 3D
- [x] 31. Replace the blue dissolve with a black pause and eased reveal. Check the cover, partial reveal and playable bank on both landscapes, Skip and the phone and desktop handoff.

ProofMac 2da5057f passed river-opening in both phone orientations and desktop, including Skip and reduced motion. On skiff-flat and skiff-hills the maximum RGB channel in the captured frames was 0 at 34.1 seconds, 127 at 35 seconds and 255 in play at 35.8 seconds. The camera and moored boat stayed fixed. Physical phone and WebGL not checked.
