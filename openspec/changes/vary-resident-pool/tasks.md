- [x] 1. Check seed coverage, uniqueness, save validation, mayor replacement and population limit.
- [x] 2. Reuse twelve meshes with distinct knit colours and proportions, including portraits and arrivals.
- [x] 3. Verify a player build and share a visual comparison of the pool.

## Verification

- `dotnet run --project Tests -c Release` passed. Across 256 seeds all 64 names appeared as founders. Each full draw has 16 different templates. Tests also cover a replacement mayor, waiting guest, restore and rejected tampering.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and `-valleyProof` at 1280×720 passed. Check Cast-*.png for all 64 residents, Runa and both hosts, and People.png for the matching portraits. All 19 baked meshes retained their original size. Only the knit flag changed.
- Shared the player captures through a temporary gallery and checked all 64 images and the enlarged view in Chrome at 390×844. Physical phone gameplay and WebGL remain unverified locally. Review whether the colour and height variations are distinct enough at village zoom.
