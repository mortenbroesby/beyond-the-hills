- [x] 1. Check main selection, stale commits and failed lookups with offline fixtures.
- [x] 2. Bound the cloud backlog and guard automatic builds and publication.
- [x] 3. Check fallback selection, release ordering, workflow syntax and documentation.

## Verification

- Queue intervention before this change. Valley 53 had already returned the Unity seat and published its ZIP. Cancelled its pending Pages job and the waiting 54 and 55 runs. The combined Valley 56 push started next.
- `bash Tools/test-release-head.sh` exercises current, stale and invalid tips, API failures, stale cloud output, same-version reuse, release order and stale or pending Mac work. Added to PR replay. A read-only check of main matched the current SHA.
- `bash -n` on each changed shell script and `actionlint .github/workflows/*.yml` (1.7.12) passed. The fallback publisher was not installed or started. The next burst of pushes after merge will exercise GitHub’s pending replacement and automatic skip behaviour.

## Continuous delivery amendment

- [ ] 4. Replay intervening pushes, invalid ancestry, unavailable history, mismatched packages and newer versions before changing the publication gates.
- [ ] 5. Cache compatible Unity intermediates and check workflow syntax, trusted boundaries and cold builds.
- [ ] 6. Verify gallery status on phone and desktop, including missing data. Update delivery guidance.
- [ ] 7. Compare actual hosted cold and warm exports and confirm public version progression under normal pushes.
