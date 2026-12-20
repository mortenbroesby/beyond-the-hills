## Delivery
- [x] 1. Test construction, shared custody and edited layouts.
- [x] 2. Add starter furnishings, storage rules, room selection and exchange controls.
- [x] 3. Verify both packaged orientations and save checks, review captures and update player guide.

## Verification
- `dotnet run --project Tests -c Release` passed 45 groups including completed layouts, protected planks, warehouse deposits, harvest credit, stale access and invalid floors.
- Packaged Mac `-valleyProof` passed in 390×844 and 844×390 including both store doors, picking the blue lid, rearrangement, private storage and save checks. Reviewed both sets of [room captures](../../../README.md#go-inside). Physical touch remains untested.
