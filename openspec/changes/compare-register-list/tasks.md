- [x] 1. Capture the current toolbar and ledger journeys with a busy village. Trace input ownership, safe areas and return state.
- [ ] 2. Compare a proof-only ListView with the same book, roster and filters. Count creation and rebinding. Retain the ordinary path.
- [ ] 3. Dispatch mouse, touch and keyboard through the panel. Exercise drag, wheel, rail, cancellation, rebind, empty results, Free time, profile, Back and Find.
- [ ] 4. Review full screens on desktop and both phone orientations with safe insets. Check world controls on return.
- [ ] 5. Compare paired Mac and Web costs, document limitations and recommend a decision. Hold adoption for owner review.

## Current Register

Mac Proof on d0f49620, Unity 6000.3.31f1. Build ValleyBuild.ProofMac and run toolbar and ledger windowed in fresh proof directories at 390×844, 844×390 and 1280×720. All six journeys passed. Register.png shows six complete entries in portrait, five at the other sizes. Last.png ends on Runa. The filter and Free time sit on the paper. The thumb stays in the rail. The book hides world controls. These sizes simulate phone proportions only.

[ScreenLists](../../../Assets/Play/ScreenLists.cs) captures the pointer and routes to [PeopleInput](../../../Assets/Play/VillageBook.cs), which uses the current roster on release. The existing toolbar proof calls PeopleInput directly. That proves offset and return logic but skips event dispatch, capture and cancellation. The current row loop paints only visible entries. A native list must demonstrate a benefit against that baseline.

The separate register-input Mac proof uses Building Rush with 32 villagers plus Runa. All three window sizes passed. It picks targets on the attached panel and sends synthetic wheel and pointer events through Toolkit. It restores the offset of 66 through Free time, reaches the last profile, checks Back at the bottom, reopens it and follows worker index 32. The portrait Follow screenshot shows Runa's card with Guide Runa and Adventure map. This does not test a physical mouse or touch. Menu actions still use the existing submit helper.
