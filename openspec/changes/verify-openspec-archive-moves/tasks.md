## 1. Archive coverage
- [x] 1.1 Reproduce the five-change rejection independently and add failing coverage tests.
- [x] 1.2 Recognize exact dated metadata moves and run regression tests in CI.
- [x] 1.3 Verify five synced requirements sets, purposes, links, strict validation and isolated and cumulative coverage.
- [x] 1.4 Survey older records for supersession and acceptance gaps without syncing them.

## Verification

The archive-only diff for #294–298 failed coverage before the fix and passed afterward. All six requirements and 17 scenarios match the archived deltas. Four task links resolve to the integrated verification heading. The five canonical specs have written purposes.

- `python3 -B Tools/test_openspec.py` passed nine Git fixture tests.
- `python3 Tools/check-openspec.py origin/main` passed for the combined change.
- `openspec validate --all --strict` passed 223 items including this tooling change.

## Older records

The 134 earlier completed checklists span 84 capabilities. Sixteen capabilities have multiple deltas. Review those together before promoting requirements. All 82 previously unfinished changes remain active.

- The permanent homes amendment in [game design](../../../game-design.md) retires the bunk order in `upgrade-cottage-bunks`. Reconcile the bunk assumptions in `compare-family-growth` and `preview-cottage-capacity` with fixed capacity before archiving. The integrated owner review in `fit-village-architecture` remains open.
- The outdoor sawmill amendment removes the enterable room. Review the room assumptions in `furnish-village-stores` and `show-room-supplies` against `keep-sawmill-outdoors`. Preserve applicable inventory rules.
- Confirm acceptance and decide which superseded records to retain as history only before the next batch. No older deltas were synced.
