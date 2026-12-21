## Delivery
- [x] 1. Verify the shared stylised mesh in the player and remove the previous import.
- [x] 2. Check both phone orientations, reduced motion and venom pool.
- [ ] 3. Owner review of the revised spider.

## Verification

- Base 6ee2148. The new shared vertex colour check failed on the imported mesh. Both spiders now reuse the original cave character shader and one generated mesh. Removed the superseded import, shader and texture.
- Unity 6000.3.31f1 ValleyBuild.Mac passed. Packaged troll-cave passed at [390×844](../../../captures/CaveSpider.png) and [844×390 with reduced motion](../../../captures/CaveSpiderWide.png). Packaged vault passed with the [rear view and venom pool](../../../captures/VenomPool.png). Checked the hiss, bounty and disappearance after the strike.
- Compare the angled brows, short teeth and rounded legs at phone scale. WebGL and physical phones untested.
