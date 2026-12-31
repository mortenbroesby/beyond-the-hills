## Playable introduction
- [x] 1. Extend river-opening to check the new beats, skipped and complete playback, recovery and handoff.
- [x] 2. Restyle in the Lantern Inn and dialogue portrait style and integrate both sets of paintings, captions, sound and the live skiff, retiring superseded assets.
- [x] 3. Verify phone, wide and desktop playback and record evidence, limitations and the revised story.

## Initial verification

- Mac ProofMac on 93685ae8, scenario `river-opening`, passed at 390×844, 844×390 and 1280×720. Start as Runa through the menu. Watch all six paintings, reveal upper-right Skip, check the dissolve, then find the unread note and fish. The proof also covers early skip, skip while docking, resume, movement, reduced motion and Village bypass.
- `node check-study.mjs` in Tools/Runa passed. Checked cast identity against FjordStories0 and the Lantern Inn. Keep the existing rig. The close-up preserves the hands and braid with softer, broader shading.
- `python3 -B Tools/test-web-assets.py --browser` passed the packaging, cache and music fixture. Strict OpenSpec and cumulative coverage passed. Physical phone, live rotation, WebGL export and a listening pass remain open. No gameplay or save format changes.

## Revise story and motion
- [x] 4. Show the promise at departure and make Signe’s plea and Runa’s reply explicit. Repaint the entire knot scene in both orientations against the Lantern Inn.
- [x] 5. Restore directional camera tweens and test meaningful movement, safe framing, captions and the handoff.
- [x] 6. Inspect real playback in portrait and both wide sizes. Record updated evidence.
- [x] 7. Replace the staged boat ride with a static mooring and verify both landscapes, a skip during the reveal, bypass and recovery.

## Revised player evidence

- Mac ProofMac on aeed2e07. `river-opening` passed at 390×844, 844×390 and 1280×720. The six captions now run from the childhood signal to the goodbye, flood, letter, response and return. The former jetty scene shows Runa tying the ribbon. The last painting pulls back. Crops at 11 points on each move stayed inside their panels across five aspect ratios, with more than 6.5% change in framing per shot.
- `skiff-flat` and `skiff-hills` passed. The ordinary camera reveals Runa on dry ground. Her empty boat stays fixed, including during Skip. The sequence ends after 28.65 seconds. No camera ride, seated capture or wake. Lower-left controls return on phone, with no joystick during the paintings or on desktop. Checked save recovery, optional letter, fishing, Village and reduced motion.
- The packaged checks cover the player at fixed sizes. A physical phone, mid-film rotation, full WebGL build and listening pass remain unverified.

## The Village We Drew
- [x] 8. Replace both sets of paintings, narration and camera timing. Keep the friends grounded and hold the drawing.
- [x] 9. Verify shot order, framing, timing, Skip, recovery and both bank variants in the packaged player. Inspect portrait, phone landscape and desktop.
- [x] 10. Redraw the letter scene against the current cast and expression sheet in both formats without aurora. Inspect the packaged result.

### The Village We Drew · packaged checks
- ProofMac with the 2bbc9bec intro passed `river-opening` at 390×844, 844×390 and 1280×720. [Childhood](../../../captures/Promise/390-Childhood.jpg) · [Farewell](../../../captures/Promise/390-Farewell.jpg) · [Flood](../../../captures/Promise/390-Flood.jpg) · [Rainy window](../../../captures/Promise/390-Letter.jpg) · [Wide letter](../../../captures/Promise/844-Letter.jpg) · [Drawing](../../../captures/Promise/390-Drawing.jpg) · [Home](../../../captures/Promise/844-Journey.jpg) · [Controls](../../../captures/Promise/390-Playable.jpg).
- The drawing gets 6.5 seconds, including a caption-free pause. The later black fade extends playback to 35.75 seconds. The five aspect checks include the farewell push and crop boundaries. Skip, unread mail, recovery, fishing and bypasses passed. Both `skiff-flat` and `skiff-hills` passed. No joystick over the film. The mobile dial returns at the lower left.
- Strict validation, cumulative coverage and `python3 -B Tools/test-web-assets.py --browser` passed. Full WebGL, physical phone, live rotation and listening remain open.
- [x] 11. Match the farewell to Runa’s cast portrait in both formats and inspect the push towards the friends.
- [x] 12. Match the crinkled drawing and Runa’s reaction across both letter paintings. Inspect the cut to the table.

ProofMac at 2da5057f passed river-opening in portrait (390×844), landscape (844×390) and desktop (1280×720). The [friends look at one another](../../../captures/Promise/844-Farewell.jpg). The blue mountains and red roof on [the folded sheet](../../../captures/Promise/390-Letter.jpg) reappear in the overhead drawing. No aurora. See the [black fade checks](../welcome-runa-by-river/tasks.md#fade-from-black-into-3d).

- [x] 13. Replace the village sketch in both orientations. Inspect the childhood, folded and unfolded views at phone and desktop sizes and check the transition to play.

ProofMac b229d5e2 passed river-opening at 390×844, 844×390 and 1280×720. Compare the [childhood picture](../../../captures/Promise/390-Childhood.jpg), [folded corner](../../../captures/Promise/390-Letter.jpg) and [drawing](../../../captures/Promise/390-Drawing.jpg). In [landscape](../../../captures/Promise/844-Childhood.jpg) the bottom edge of the page runs out of frame at the table. Both faces and the heart remain visible and the [later reveal](../../../captures/Promise/844-Drawing.jpg) shows the whole drawing. No live phone or WebGL check.

## Reading time

- [x] 14. Extend all six full-opacity intervals, preserve the reveal and check the recording length and handoff boundary.
- [x] 15. Run the packaged opening at desktop and both phone sizes. Inspect the added reading time, Skip, bypasses and the return to play.

Unity 6000.3.31f1 ProofMac at 2aa6bbb6 passed `river-opening` from Play → River Meadow → Start as Runa. The six captions were at full opacity at 5.70, 12.50, 19.25, 25.50, 30.75 and 35.50 seconds. Each sample falls in the extra reading time relative to that painting’s start. The film was still active at 39.24 seconds and had handed back control by 39.26 seconds. The valley clock stayed still through the film. Signe’s letter remained unread.

| Window | Caption during extra time | Return to play |
| --- | --- | --- |
| 390×844 | [Farewell with Skip at top right](../../../captures/Promise/Reading/390-Farewell.jpg) | [Stick beside the field kit](../../../captures/Promise/Reading/390-Playable.jpg) |
| 844×390 | [Signe’s letter](../../../captures/Promise/Reading/844-Letter.jpg) | [Stick at bottom left](../../../captures/Promise/Reading/844-Playable.jpg) |
| 1280×720 | [Flood](../../../captures/Promise/Reading/1280-Flood.jpg) | [Mouse layout](../../../captures/Promise/Reading/1280-Playable.jpg) |

All 18 caption views fit. Tap and pointer reveal, timeout, Skip during a painting and during the dissolve, restore, reduced motion and village bypass passed. The stationary landing passed `skiff-flat` at 844×390 and `skiff-hills` at 390×844. The 640×360 `river-film` recording advances in 0.05 second steps for 790 frames. Frame 784 still shows the bank alone. The controls appear on frame 785 (39.25 seconds). These are player timeline checks. Human reading speed, physical touch, audio and WebGL were not tested.
