## Playable introduction
- [x] 1. Extend river-opening to check the new beats, skipped and complete playback, recovery and handoff.
- [x] 2. Restyle in the Lantern Inn and dialogue portrait style and integrate both sets of paintings, captions, sound and the live skiff, retiring superseded assets.
- [x] 3. Verify phone, wide and desktop playback and record evidence, limitations and the revised story.

## Verification

- Mac ProofMac on 93685ae8, scenario `river-opening`, passed at 390×844, 844×390 and 1280×720. Start as Runa through the menu. Watch all six paintings, reveal upper-right Skip, check the dissolve, then find the unread note and fish. The proof also covers early skip, skip while docking, resume, movement, reduced motion and Village bypass.
- [Friends](../../../captures/Promise/390-Childhood.jpg) · [Signe and Skip](../../../captures/Promise/390-Flood.jpg) · [letter](../../../captures/Promise/390-Letter.jpg) · [knot](../../../captures/Promise/390-Knot.jpg) · [path](../../../captures/Promise/390-Path.jpg) · [crossing](../../../captures/Promise/390-Journey.jpg). The joystick returns at the lower-left safe edge on [portrait](../../../captures/Promise/390-Playable.jpg) and [landscape](../../../captures/Promise/844-Playable.jpg). Desktop uses mouse controls.
- `node check-study.mjs` in Tools/Runa passed. Checked cast identity against FjordStories0 and the Lantern Inn. Keep the existing rig. The close-up preserves the hands and braid with softer, broader shading.
- `python3 -B Tools/test-web-assets.py --browser` passed the packaging, cache and music fixture. Strict OpenSpec and cumulative coverage passed. Physical phone, live rotation, WebGL export and a listening pass remain open. No gameplay or save format changes.

## Revise story and motion
- [x] 4. Show the promise at departure and make Signe’s plea and Runa’s reply explicit. Repaint the entire knot scene in both orientations against the Lantern Inn.
- [ ] 5. Restore directional camera tweens and test meaningful movement, safe framing, captions and the handoff.
- [ ] 6. Inspect real playback in portrait and both wide sizes. Record updated evidence.
- [ ] 7. Replace the staged boat ride with a static mooring and verify both landscapes, a skip during the reveal, bypass and recovery.
