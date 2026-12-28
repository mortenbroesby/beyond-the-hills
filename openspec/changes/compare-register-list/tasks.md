- [x] 1. Capture the current toolbar and ledger journeys with a busy village. Trace input ownership, safe areas and return state.
- [x] 2. Compare a proof-only ListView with the same book, roster and filters. Count creation and rebinding. Retain the ordinary path.
- [x] 3. Dispatch mouse, touch and keyboard through the panel. Exercise drag, wheel, rail, cancellation, rebind, empty results, Free time, profile, Back and Find.
- [x] 4. Review full screens on desktop and both phone orientations with safe insets. Check world controls on return.
- [x] 5. Compare paired Mac and Web costs, document limitations and recommend a decision. Hold adoption for owner review.

## Current Register

Mac Proof on d0f49620, Unity 6000.3.31f1. Build ValleyBuild.ProofMac and run toolbar and ledger windowed in fresh proof directories at 390×844, 844×390 and 1280×720. All six journeys passed. Register.png shows six complete entries in portrait, five at the other sizes. Last.png ends on Runa. The filter and Free time sit on the paper. The thumb stays in the rail. The book hides world controls. These sizes simulate phone proportions only.

[ScreenLists](../../../Assets/Play/ScreenLists.cs) captures the pointer and routes to [PeopleInput](../../../Assets/Play/VillageBook.cs), which uses the current roster on release. The existing toolbar proof calls PeopleInput directly. That proves offset and return logic but skips event dispatch, capture and cancellation. The current row loop paints only visible entries. A native list must demonstrate a benefit against that baseline.

The separate register-input Mac proof uses Building Rush with 32 villagers plus Runa. All three window sizes passed. It picks targets on the attached panel and sends synthetic wheel and pointer events through Toolkit. It restores the offset of 66 through Free time, reaches the last profile, checks Back at the bottom, reopens it and follows worker index 32. The portrait Follow screenshot shows Runa's card with Guide Runa and Adventure map. This does not test a physical mouse or touch. Menu actions still use the existing submit helper.

## Candidate observations

The first native run passed the wheel and selection assertions but painted a seventh portrait over the paper tabs. Its thumb was invisible. The game uses an empty theme, so the control needs explicit clipping, viewport geometry and thumb styling. Applying only the rail style left a scroll range of 173 on a list needing 2,335.5 and lost the offset on return. Stretching the viewport to the paper restored scrolling. In portrait the native three-unit wheel event moved 54 layout units and paper moved 66. Both reached the same last person.

## Mac timing

The [timing journey](design.md#reproduction) ran at 1280×720 on Unity 6000.3.31f1. Three pairs completed. Idle is the map, still is the open book, scroll traverses the list and travel follows the moving camera. Each cell gives the median of run medians and the median of run p95s for whole-frame microseconds, then the same statistics for allocation samples in bytes. The last column gives the median single-frame command intervals in microseconds.

| Mode | Idle | Still | Scroll | Travel | Open / Back / Close |
|---|---|---|---|---|---|
| paper | 25908/33570 · 634/634 | 33312/33785 · 574/574 | 33310/33730 · 558/22918 | 25370/41979 · 2874/3718 | 32645 / 33069 / 33289 |
| native | 25676/33450 · 634/634 | 33286/33945 · 398/398 | 33282/33650 · 398/495 | 25411/48028 · 2874/6050 | 32592 / 33388 / 33508 |

Native created six rows per visit and bound 33 times. Whole-frame scrolling remained near 33 ms. The two later custom runs both measured 22,918 bytes at p95, compared with 495 bytes in both later native runs. On the first traversal the paper p95 reached 736,430 bytes and 46.5 ms. Assets may warm across runs, so keep that outlier separate from steady performance. The travel control varied outside the list and does not establish a causal effect. Both timing players use the same source snapshot before the recycled-focus fix. The cost of the later focus changes has not been measured.

## Mac input and layout

- At 390×844, 844×390 and 1280×720, register-input on the candidate followed the last worker after the Free time and profile round trips. Portrait created eight rows and performed 14 binds. The other sizes created six and performed 11 binds. The earlier baseline reached the same worker. The paper tabs remain clear of recycled rows. The last row is fully readable at each size.
- On both paths register-touch cancelled, tapped the first row, returned, dragged the mouse thumb to the final entry and scrolled by touch without opening a profile. All three sizes reached the end of the rail (2,335.5 in portrait, 2,100 at the two wider sizes). The synthetic touch drag moved 140 units with no selection. These are pooled Unity events, not physical devices.
- In register-keys the candidate ignored a press released after recycling. Back restored focus to Marta. Navigation submit opened her again. Initially Runa inherited Marta's highlight after filtering. Clearing focus on identity changes removed it. Inspected Focused, Free and Empty with 18/30/12/20 pixel left/top/right/bottom test insets. One-match and empty filters passed, and Everyone restored all entries. Neither the book nor the profile shows a world joystick. The Find action opens a resident card. The extended register-input proof selects Guide Runa from that card. All six runs returned to personal control. Compared Guide.png byte for byte between implementations at each size and inspected the screens. The joystick sits at bottom left on both simulated phones and stays hidden at desktop size. Hall and Enter sit immediately above the right-hand tools.
- At 1280×720 run register-drag with and without VALLEY_LISTVIEW=1. The proof fails on an unintended activation and separately reports travel. The same 120-unit mouse content drag moved paper by 120 and ListView by zero. Neither opened a profile. **Reject native replacement as tested.** The current renderer already limits drawing to visible people. A replacement needs the existing mouse gesture, dependable focus and an implementation simpler than maintaining a second gesture path. Keep Goods and Build unchanged.

## Web timing

Chrome 159.0.8154.108 completed the three pairs at 1280×720. Same snapshot, journey and units as Mac. Each native visit created six rows and bound 33 times.

| Mode | Idle | Still | Scroll | Travel | Open / Back / Close |
|---|---|---|---|---|---|
| paper | 30000/32000 · 386/386 | 33000/36000 · 354/354 | 36000/43000 · 330/18650 | 28000/131000 · 1938/2598 | 30000 / 35000 / 34000 |
| native | 30000/32000 · 386/386 | 33000/36000 · 250/250 | 35000/37000 · 250/299 | 27000/134000 · 1938/2484 | 30000 / 35000 / 35000 |

Both later traversals measured 18,650 versus 299 bytes at p95. Scroll frame p95 was 38 versus 38 ms and 43 versus 37 ms on those pairs. The median difference of 1 ms is one timer tick. The first paper traversal went first overall, reached 735,602 bytes at p95 and opened in 150 ms. The first native open took 94 ms. These are not independent cold starts. The browser comparison uses programmatic offsets, not a physical touch or mouse journey.

Keep the current Register. Investigate allocations as new portraits scroll into view separately. The repeated allocation difference merits investigation, but does not justify losing mouse drag or shipping two paths. Adoption remains on hold for owner review.
