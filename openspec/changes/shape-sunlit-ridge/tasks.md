## 1. Sunlit ridge
- [x] 1.1 Test continuous slopes, same-build recovery, edits and settlement travel.
- [x] 1.2 Shape the ridge and tune the light and grass in matched player views.
- [x] 1.3 Refresh the Highlands card and check packaged Mac and Web starts.

## Verification
- `dotnet run --project Tests -c Release -- --hillside` passed. Checked 19 columns, recovered edited land, tested settlement travel and deliveries.
- ProofMac `hillside` passed at 1280×720, 590×992 and 844×390. Compared Highlands, Summit, Rear and Crest with the baseline and painting. The first mound was too short. Extended the crest, removed a bright seam at the edge and reduced distant grass contrast. The painted trees are more sparsely spaced. ProofMac `landscapes` supplied the map card and portrait `threshold` passed.
- Packaged Web passed a touch journey through both cards, rotation (390×844 and 844×390), Grassy Highlands village and manual planning with no browser errors. Checked the public WASM and data bytes. The settlement survey includes explored land beyond the starting fog.
- Physical phone performance and owner visual acceptance remain open. No external terrain package was installed.
- After review, removed the unused older generator. ProofMac recovery caught a nonzero spare coordinate on flat ground. Restored zero and reran recovery, hillside and landscapes. Camera movement, foreign-build rejection and current-build recovery passed. The captured Highlands card matched byte for byte.
