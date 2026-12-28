- [x] 1. Compare existing row counts and allocations in a packaged player.
- [x] 2. Exercise scrolling, filter changes and Back without changing input ownership.
- [x] 3. Inspect matched portrait, landscape and desktop captures including the return to world controls.

## Register comparison on f30bbf88

Decision 27. I can drag through People, check Free time, return to the last resident and follow Runa. The existing hit test and paper remain. A slot keeps the same portrait, labels and divider elements while its roster position is visible. The spare row covers a partial entry or sits outside the clip. Each draw uses the current filter and current resident.

Mac player, Unity 6000.3.31f1. Temporary instrumentation in Mac Proof with development enabled compared both row loops in the same binary. Use Building Rush, open People, warm for 38 frames and set peopleOffset to listLimit times i/119 for i from 0 to 119, twice. Read GC Allocated In Frame two frames behind each offset. Start fresh processes in original, revised, revised, original order. Exclude screenshots. The ordinary proof counters gave only zeros. The first longer diagnostic encountered an independent road assertion on frame 349. Keep the two 120-frame traversals below that assertion.

| At 1280×720 | Original | Retained rows |
|---|---:|---:|
| Viewport children | 29–36 | 36 |
| Second traversal median bytes | 558 | 558 |
| Second traversal p95 bytes | 22,918 | 684 |
| Second traversal peak bytes | 23,044 | 702 |

Both pairs agreed on all four rows. First traversal p95 stayed around 375 KB and peak near 2.84 MB. This change reduces repeat scrolling spikes. First use still needs separate investigation.

Replayed the paper branch of #432's input journeys with synthetic pointer events in the Mac player. Content drag moved 120 units on desktop. Touch drag moved 140 in both simulated phone orientations. Neither opened a profile. Cancellation, scrollbar, last selection, Free time, Back, Find and Guide Runa passed. Across 26 screenshot pairs 24 were byte-identical. Desktop Last and Returned differed at two pixels on a name. The rail and tabs stayed on the book. Guide restored the joystick at lower left on 390×844 and 844×390, hidden on 1280×720. Hall stayed above the tools. No Web or physical phone benchmark.

A separate arithmetic sweep of 61,710 combinations of viewport height, count and offset kept all slots distinct and in bounds. Floating-point row boundaries can differ from the full scan by less than 0.0001 layout units. Benchmark branches and scripts are excluded from the delivery.

After removing the temporary instrumentation, the normal ProofMac build passed toolbar and ledger at all three sizes and dock on both phone layouts. The toolbar now verifies that the last visual survives both a content drag and a thumb drag. The joystick base stayed anchored during drag and release.
