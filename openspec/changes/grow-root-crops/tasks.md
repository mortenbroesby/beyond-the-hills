## 1. Root crops
- [x] 1.1 Cover garden and field production, recovery, validation and supper with focused tests.
- [x] 1.2 Implement full simulation cycles for both roots and preserve grain work.
- [x] 1.3 Provide anchored planting controls, stock and order feedback.
- [x] 1.4 Model the crops and loads and increase soil detail.
- [x] 1.5 Verify player views, controls, regressions and document results.

## Verification

- `dotnet run --project Tests -c Release` and the focused `-- --root-crops` run passed. Both personal and crew deliveries feed supper. The tests cover recovery in transit, a full granary, met grain targets, seasons and one mixed seed rotating between carrots and potatoes alongside grain.
- Unity 6000.3.31f1 `ValleyBuild.ProofMac` with `-valleyScenario roots` and `crops` at 1320×840, 390×844 and 844×390. Reviewed Fields, seed choices and paint feedback. The crew planted both roots with no grain seed and restored both baskets on the way to the gate. RootBeds stages mature crops beside harvested earth separately from those deliveries. The first angle obscured the planting with the hall roof, so the proof turns toward the hall from the field.
- Reviewed `dock` in both phone layouts. The base stayed at the lower left through rest, drag and release before and after founding. The crop panels remained anchored with room for their buttons.
- Physical phone input and WebGL remain untested. The next tuning question is whether potatoes merit a cooking bonus beyond the existing shared supper portions.
