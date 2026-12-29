## 1. Woodland trial
- [x] 1.1 Reproduce the directional bias and check sampling and trunk containment.
- [x] 1.2 Mix tree placement and offset trunks while retaining crest, banks and clearance semantics.
- [x] 1.3 Check streaming, clearing and matched player views at lakes and ridge, including phone framings.
- [x] 1.4 Owner reviewed the matched comparison and approved adoption in the main game.

## Verification
- The original ProofMac lakes run failed the new check at the meadow lake. Of 13,268 decorative trees in the streamed window, none shifted and the two diagonals had 6,968 and 12,239 adjacent pairs. The trial had 12,877 trees with 4,638 and 4,646 pairs. 11,935 roots moved more than 0.1 cell from centre. All stayed within 0.33 cell on either axis.
- Release --reach and --hillside passed. ProofMac lakes passed at 1280×720, 390×844 and 844×390 at all four bearings and a close 45° view. Compared MeadowLake0, HighlandsTarn45 and grove-edge Close0After with the same cameras before the change. ProofMac clear-site, recovery (including window eviction and regeneration), grove-edge and hillside passed.
- Decorative clearance locations can differ on a fresh game. No changes to the managed trees, their harvest, or the occupancy rules. No physical phone or WebGL trial yet.
