## Work

- [x] 1. Test duplicate, partial, reverse, blocked and zero-length roads, junctions, crossings, restoration, parallel gaps and measured plank arrival.
- [x] 2. Implement explicit edges, route estimates and atomic validation in the simulation. Check saved state.
- [x] 3. Render separate paved and worn edges and a full preview with alternate bend, timing, correction and cancellation.
- [ ] 4. Exercise planning, rejection, restoration and preview clearing in player proof, touch and mouse. Check combined settlement behaviour and update the manual.
- [x] 4.1 Verify the hall shortcut and a workplace gate as route endpoints.
- [ ] 5. Owner playtest of route clarity and the value of the shortcut.

## Evidence

- `dotnet run --project Tests -c Release` caught the old reverse duplicate. The new six-step route takes 1.2 seconds instead of 2.7. In a separate delivery test, paving half a second after dispatch reduced the remaining journey from 36 to 16 ticks (1.8 to 0.8 seconds). Production still depends on staffing and supplies.
- Unity Mac `-valleyProof` at 1280 × 720 and 390 × 844 passed gate selection, cancellation, same-build restore, foreign-build rejection, settlement fields and role switching. Compare the [gate preview](../../../captures/GateRoad.png), [blocked retrace](../../../captures/RoadOverlap.png) and [finished junction](../../../captures/RoadJunction.png).
