## Playable introduction
- [x] 1. Extend river-opening to check the new beats, skipped and complete playback, recovery and handoff.
- [x] 2. Restyle in the Lantern Inn and dialogue portrait style and integrate both sets of paintings, captions, sound and the live skiff, retiring superseded assets.
- [x] 3. Verify phone, wide and desktop playback and record evidence, limitations and the revised story.

## Initial verification

- Mac ProofMac on 93685ae8, scenario `river-opening`, passed at 390×844, 844×390 and 1280×720. Start as Runa through the menu. Watch all six paintings, reveal upper-right Skip, check the dissolve, then find the unread note and fish. The proof also covers early skip, skip while docking, resume, movement, reduced motion and Village bypass.
- [Friends](../../../captures/Promise/390-Childhood.jpg) · [farewell and Skip](../../../captures/Promise/390-Farewell.jpg) · [flood](../../../captures/Promise/390-Flood.jpg) · [letter](../../../captures/Promise/390-Letter.jpg) · [knot](../../../captures/Promise/390-Knot.jpg) · [crossing](../../../captures/Promise/390-Journey.jpg). The joystick returns at the lower-left safe edge on [portrait](../../../captures/Promise/390-Playable.jpg) and [landscape](../../../captures/Promise/844-Playable.jpg). Desktop uses mouse controls.
- `node check-study.mjs` in Tools/Runa passed. Checked cast identity against FjordStories0 and the Lantern Inn. Keep the existing rig. The close-up preserves the hands and braid with softer, broader shading.
- `python3 -B Tools/test-web-assets.py --browser` passed the packaging, cache and music fixture. Strict OpenSpec and cumulative coverage passed. Physical phone, live rotation, WebGL export and a listening pass remain open. No gameplay or save format changes.

## Revise story and motion
- [x] 4. Show the promise at departure and make Signe’s plea and Runa’s reply explicit. Repaint the entire knot scene in both orientations against the Lantern Inn.
- [x] 5. Restore directional camera tweens and test meaningful movement, safe framing, captions and the handoff.
- [x] 6. Inspect real playback in portrait and both wide sizes. Record updated evidence.
- [x] 7. Replace the staged boat ride with a static mooring and verify both landscapes, a skip during the reveal, bypass and recovery.

## Revised player evidence

- Mac ProofMac on aeed2e07. `river-opening` passed at 390×844, 844×390 and 1280×720. The six captions now run from the childhood signal to the goodbye, flood, letter, response and return. The [full jetty scene](../../../captures/Promise/844-Knot.jpg) shows Runa tying the ribbon. The last painting pulls back. Crops at 11 points on each move stayed inside their panels across five aspect ratios, with more than 6.5% change in framing per shot.
- `skiff-flat` and `skiff-hills` passed. The ordinary camera reveals Runa on dry ground. Her empty boat stays fixed, including during Skip. The sequence ends after 28.65 seconds. No camera ride, seated capture or wake. Lower-left controls return on phone, with no joystick during the paintings or on desktop. Checked save recovery, optional letter, fishing, Village and reduced motion.
- The packaged checks cover the player at fixed sizes. A physical phone, mid-film rotation, full WebGL build and listening pass remain unverified.

## The Village We Drew
- [ ] 8. Replace both sets of paintings, narration and camera timing. Keep the friends grounded and hold the drawing.
- [ ] 9. Verify shot order, framing, timing, Skip, recovery and both bank variants in the packaged player. Inspect portrait, phone landscape and desktop.
- [ ] 10. Redraw the letter scene against the current cast and expression sheet in both formats without aurora. Inspect the packaged result.
