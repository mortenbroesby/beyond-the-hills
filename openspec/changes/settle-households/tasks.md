## Delivery
- [x] 1. Reproduce involuntary moves and test stable occupancy, departure, vacancies and checkpoint validity.
- [x] 2. Exercise paired rests, solo fallback and replay. Show the household in cottage inspection.
- [x] 3. Run dotnet run --project Tests -c Release, strict OpenSpec and coverage checks. Record packaged evidence and outstanding acceptance.

## Evidence
The seven-day mayor replay originally failed when removing the first cottage moved neighbours in surviving cottages. It now preserves all six unaffected residents. PlannerTests covers the next vacancy after a departure, malformed claims, a furnished pair, a short-staffed household and restoring the walk.

## Player acceptance
In Village, inspect a cottage before and after dismantling another. Compare names from Runa's door view. Order a table and seats, leave both occupants off duty and look for Resting together before supper. Check whether the break is frequent enough to discover during ordinary play. Population growth and household supplies remain separate work.

## Verification on the implementation
- `dotnet run --project Tests -c Release` passed 76 groups. The independent planner run also reproduced the paired walk and the solo fallback.
- `openspec validate --all --strict` passed 93 items. `python3 Tools/check-openspec.py origin/main`, generated valley and production checks and the four production tests passed.
- Unity 6000.3.31f1 built the Mac player. The 844×390 proof rejected a foreign checkpoint, restored the current save and completed seven suppers with four cottages. Cottage.png showed Marta and Liv together in Cottage 4 on Spring 8. This capture checks the household label. The frequency and appearance of shared rests in live play and the portrait door view still need acceptance.
