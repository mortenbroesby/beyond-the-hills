## Implementation and verification

- [x] 1. Pin isolated arrival, processing and delivery transitions before splitting the worker loop into task-specific handlers.
- [x] 2. Check speed and fractional progress separately from the town, and repeat the one-tick cases after extraction.
- [x] 3. Run full Release and properties, matched crowd replays, Village Lab opening, busy and winter comparisons, full Mac proofs in both orientations, strict validation and coverage.

## Verification

Baseline df38c3f0. Release --site-work passed before and after the extraction. Added 768 drive histories and a district completion check. The full Release suite, all 680 generated cases and both --crowd-profile states passed. The original simulation tree was unchanged from 23edf26e.

Ran Tools/VillageLab/lab.py run for opening, busy and winter on the same simulation before and after. Compared each scenario and the entire runs array, excluding only source metadata. All 352 days across 50 villages matched, including daily state hashes. ValleyBuild.ProofMac with -valleyProof reached VALLEY PASS in both orientations before and after. All 806 captures were present on both runs, 797 byte-identical. No Web or device claims.
