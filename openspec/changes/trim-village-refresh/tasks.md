## Profile and improve the village
- [ ] 1. Measure the live refresh groups on a repeatable packaged workload and identify the largest cost.
- [ ] 2. Optimize that cost and verify matching visuals, camera and state changes against the baseline.
- [ ] 3. Compare packaged Mac and Web results, memory and saves. Record limits and next action.

## Measurement checks

The old report accepted a single partial idle.residents record. The updated reader rejects partial measurements across both players and phases. Replaying the original consolidate-valley records still produces identical output. Use the same profile builds and command lines as [Building rush](../consolidate-valley/players.md). Append `-refreshSample "$D/sample"` to the Mac player command for 300 fixed frames plus separate Village, Close and Return captures. Use a fresh folder and log per run. Field rows count under buildings. The remainder is computed per frame before percentile sorting.
