## 1. Retire completed evidence
- [x] 1.1 Pin historical links and remove only unchanged capture media.
- [x] 1.2 Verify the inventory, archived targets, surviving evidence and strict validation.

## Verification

- Compared the staged deletion set with the media inventory from `git ls-tree -r -l 7076672 captures/`. Removed 1,064 files totalling 665,670,223 bytes. Reports and CSV retained.
- Checked all 1,733 pinned targets against that Git tree and all remaining relative capture links against the cleaned tree. Recovered the timelapse with `git show` and matched its blob ID.
- Ran strict OpenSpec validation, cumulative coverage and diff whitespace checks. Git history remains intact. No runtime changes.
