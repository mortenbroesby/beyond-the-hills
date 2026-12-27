## A night at the Lantern Inn

- [x] 1. Start with failing checks for access and voluntary participation. Reserve the yard and route, keep ordinary starts unchanged and show the keeper and evening gathering.
- [x] 2. Add letters, follow-up, attendance, lodging, stories and a repeatable stone game. Check time, consent, village work, recovery and invalid saves.
- [x] 3. Connect personal controls and world interaction. Run an integrated Mac proof through a later visit and founding.
- [x] 4. Review the diff, capture the result, run simulation, terrain and scoped OpenSpec checks and record limitations.

## Evidence · 26 December 2026

Decisions 08, 11, 16, 18 and 27. Walking previously went through the future inn, and the initial story check failed against the missing mail API. [Ground checks](../../../Tests/InnGroundChecks.cs) now protect the doorway next to a farm and reject malformed saves. [Evening checks](../../../Tests/InnEveningChecks.cs) cover missed evenings, both game outcomes, stories, packed shelters, village progress, ordinary openings and reloads.

- Passed `dotnet run --project Tests -c Release`, `python3 Tools/valleys.py --check`, `python3 Tools/check-openspec.py 45589d2` against verified main and `openspec validate --all --strict`.
- Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyScenario lantern` at 1280 × 720 and 390 × 844. [Desktop journey](../../../README.md#an-evening-at-the-lantern-inn), [portrait game](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Lantern/Portrait.jpg), [the new story after founding](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Lantern/VillageTale.jpg). Read, leave, reload, accept and attend. Save after the first move and win on return. Stay overnight, build the shelter, call the cart through the inbox and return after raising the hall. The keeper recognises Runa. The proof uses mapped controls and one direct walk to the chosen home.
- The visitors are ambient figures, with no change to staffing. Edda uses an existing kerchief outfit. The inbox replaces yesterday’s invitation with today’s. Physical touch, WebGL and owner acceptance remain open. Next question is whether an evening every day feels right and whether the bed should stay free.
