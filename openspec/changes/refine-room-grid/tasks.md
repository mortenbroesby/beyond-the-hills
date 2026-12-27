## Delivery
- [x] 1. Test fine paths, placement, limits, storage and restore.
- [x] 2. Implement footprint validation, picking, preview and multiple chests.
- [x] 3. Check both player orientations and four bearings, update evidence and guide.

## Verification
- Integrated discovery PR #40 at `8e77eb9`. The lost cabin keeps its fixed cache. It cannot grant access to personal storage.
- `dotnet run --project Tests -c Release` passed 42 groups, including preview rollback, nine pieces, blocked access, overlap, full-footprint removal and private inventory.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` passed at 390×844 and 844×390. Verified all 81 floor targets and chest lid selection across four bearings, sleep, indoor storage, same-build restore, foreign-build rejection and single-use discoveries.
- [Placement](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageGrid.png) · [Two beds and two chests](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageFloor.png) · [Reverse view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CottageReverse.png) · [Woodcutter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/InsideWoodcutter.png)
- `openspec validate --all --strict` passed 41 items. `python3 Tools/check-openspec.py origin/main` and `python3 Tools/valleys.py --check` passed.
- Physical phone testing remains open, especially the precision of tapping adjacent squares.

## Adjacent furniture review
- [x] 4. Exercise adjacent lids from every camera bearing and prioritize visible furniture before floor fallback. PR #39 review identified that a floor hit could cover another chest.

The first grid specification was committed in `b794b60`, parent of the implementation `763e14b`. The adjacent picking scenario followed in `e474608`. The packaged 844×390 proof first failed with “Adjacent lid selected the wrong chest”. After checking the visible mesh bounds first, both 844×390 and 390×844 reported VALLEY PASS. The test verifies an actual projection overlap, selection at all four bearings and removal without deleting the neighbouring chest. With village-first play integrated the Release simulation passed 43 groups and strict OpenSpec validation passed 42 items.
