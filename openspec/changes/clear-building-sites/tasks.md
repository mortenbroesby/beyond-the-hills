## Clear building sites

- [x] 1. Confirm and reserve eligible rotated sites, preserving protected plots and claimed work.
- [x] 2. Clear in worker time, retain logs from mature timber, validate and resume without premature deliveries.
- [x] 3. Display a faint outline, remaining foliage, preview cost and worker activity.
- [x] 4. Exercise simulation and packaged journeys, review UI, update guide and run strict and cumulative checks.

## Evidence

Follow-up to #350 (c94b6988). Decisions 01, 08, 16, 18 and 27. The extra clearing work applies to direct Village building cards. The mayor continues to avoid managed trees. The square, bonfire and solo stops keep their own placement rules.

- `dotnet run --project Tests -c Release` passed. ConstructionBudgetChecks.ClearSite also passed directly with the final claim check. Both difficulties cover rotation, preview, a claimed tree, cancel, suspend, duplicate rejection, same-build restore, brush before timber and exactly one log home. The six first-hour simulations retained independent play, six neighbours without orders and 14 of 14 fed with planning.
- Unity ProofMac clear-site passed at 390×844, 844×390 and 1280×720. Inspected Builds/Hour-{width}-clear-site Preview, Reserved, Order, Outline, Stakes, Cottage, Bush and AfterBrush. Clear & build stays in the bottom construction bar. The reservation leaves the site visible. Tapping the outline puts inspection below the site in portrait or at lower left in wide views. The worker clears a real fir, reloads during the cut, completes the cottage and clears a separate bush without creating timber.
- Inspected the mobile dock before and after founding in both orientations. SoloRest, SoloDrag, SoloRelease, FoundedRest, FoundedDrag and FoundedRelease keep the base beside the action bar at bottom left. Mouse has no joystick. No physical touch, web or manual deployment.
- Staged coverage via `python3 Tools/check-openspec.py origin/main`, `git diff --cached --check` and `openspec validate --all --strict`. Remaining owner playtest question is the contrast of the faint rim at distant zoom.
- [x] Recheck the recovery journey when a sawmill order needs clearing. The proof verifies the exact kind and coordinates for six builds and distinguishes an unobstructed reservation from an inspected clear site. ProofMac recovery restored cargo and rejected a foreign build at 390×844, 844×390 and 1280×720.
