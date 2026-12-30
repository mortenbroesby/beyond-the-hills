## Work
- [x] 1. Use the existing story portrait for Start as Runa.
- [x] 2. Verify the packaged start screen in portrait, landscape and desktop and exercise both landscape choices.

Unity 6000.3.31f1 `ValleyBuild.ProofMac`, `VALLEY_PHONE_INSETS=1`, `-valleyScenario satin-menu` passed [portrait](../../../captures/IllustratedStart/390-844.png), [landscape](../../../captures/IllustratedStart/844-390.png) and [desktop](../../../captures/IllustratedStart/1280-720.png). Reviewed the entire start panel, unchanged divider and village icon. The scenario starts Runa in Grassy Highlands, continues and starts an Easy village in River Meadow. No physical phone or WebGL playtest.

- [x] 3. Replace the single house on the village row and recheck both choices at phone and desktop sizes.

Generated VillageStart from the game’s ValleyScenes and FjordActions illustrations. Standalone and WebGL imports are capped at 128 pixels. Rebuilt and repeated all three satin-menu scenarios with the painted pair. The initial windmill version is preserved at f12d00e1. The Home icon elsewhere is unchanged.

- [x] 4. Replace only VillageStart with the three buildable homes from revised C. Verify both starts and the unchanged solo row on phone and desktop.

Revised C. Imported the three homes as VillageStart and repeated ProofMac satin-menu with the same inset fixtures. All three passed. Compared decoded pixels with the previous captures. Changes were confined to the village image at 390 × 844 (50 × 50 bounds), 844 × 390 (33 × 34) and 1280 × 720 (65 × 65). Runa and all other screen pixels matched. The capture links above show this revision.

- [ ] 5. Place Runa above the village and verify the adjoining rows, both destinations and the three menu layouts.
- [ ] 6. Check browser replay tap positions against the new row order and validate the scripts.
