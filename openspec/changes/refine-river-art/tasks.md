- [x] 1. Create and import original species and water art.
- [x] 2. Replace the geometric rendering and preserve gameplay and layout.
- [x] 3. Check species crops and packaged fishing journeys.
- [ ] 4. Owner visual acceptance.

## Evidence

- Decisions 08 and 27. Two original 1024 × 1536 PNGs add 4,808,152 source bytes. The browser uses the existing 512-pixel preview override and requests full detail on demand. See art-direction.md and the checked-in TextureImporter settings.
- `dotnet run --project Tests -c Release -- --angling` passed. ProofMac long-cast and reeling passed at 390×844, 844×390 and 1280×720. The scripted fishing checks include a restored hook, landing and escape.
- Inspected Builds/Hour-{390,844,1280}-long-cast including Cast, Fight, Pike, Trout and SilverTrout. Compared the old geometric profiles and the first softer import to the final sharper portrait. The same sheet supplies all three fish sizes. The water fills the lane without moving the catch boundaries. No new controls or simulation changes.
- Browser streaming, physical touch devices and owner visual acceptance remain open.
