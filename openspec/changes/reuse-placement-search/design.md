## Decisions

Keep the two-ended cardinal search. Join the reachable sets only on contact and continue the anchor queue for the next gate. Preserve access flags and endpoint rules. After #439 the meadow has no projected cuts. Use current walkable terrain and obstacles. Never reuse results across proposals.

## Risks and verification

Reuse the search within each candidate and challenge disconnected gates and changed obstacles. Compare placement, simulation and replay outcomes, timing and packaged crowd checks.
