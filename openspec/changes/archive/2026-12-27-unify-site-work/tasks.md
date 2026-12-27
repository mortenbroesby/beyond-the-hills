## Site work

- [x] 1. Characterize competing orders and suspension versus removal against the original implementation.
- [x] 2. Share selection, coordinate trips, hammer pickup and recall. Repeat focused tests and check material custody.
- [x] 3. Compare deterministic replay, run regression suites and verify the integrated player after the profiling window.
- [x] 4. Check cumulative coverage, strict specs and review on the current head.

## Focused evidence

On f8afe843 with the characterization tests and again after extraction, `dotnet run --project Tests -c Release -- --site-work` passed. The same two workers took demolition then room fitting, the first unappointed worker borrowed a hammer and the other carried one plank. Tested unstaffed work, recall of a food pickup and a carrier, and reindexing after removal only. Included RoomOrderChecks, DismantleChecks and BuilderChecks for recovery, interruption, return of goods, crew and hammer constraints.

See [combined verification](../2026-12-27-isolate-construction-work/tasks.md#integrated-verification-for-294298) for replay, recovery, player and performance evidence.
