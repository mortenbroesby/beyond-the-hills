## 1. Share the controls
- [x] 1.1 Check shortcut and action geometry, share field rendering and preserve cave routes.
- [x] 1.2 Verify the packaged layouts, update guidance and record evidence.

## Verification
- Unity ProofMac with simulated safe areas, using `-valleyScenario`. All 16 runs passed. Ran mine-header and gem-mine at 320×568, 390×844, 844×390 and 1280×720. Also ran red-door, copper, phone and touch-kit at 390×844, dock at 390×844 and 844×390 and targets at 390×844 and 1280×720.
- Reviewed [arrival, mining, progress and landscape](../../../art-direction.md) plus the door, ladder, menus and return. The dial remains at the lower-left safe edge. Outdoor SoloRest, SoloDrag, SoloRelease and their Founded counterparts kept the same base in both phone orientations. Desktop uses mouse and keys.
- `dotnet run --project Tests -c Release` passed. No fresh WebGL or hardware iPhone test. Owner visual acceptance is pending.
