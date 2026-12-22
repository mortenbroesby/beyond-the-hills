## 1. Site references

- [x] 1.1 Test placement, cancellation, restore, numbering and invalid references.
- [x] 1.2 Implement numbering and update reports, labels and proof fixtures.
- [x] 1.3 Check multiple suppliers, orders and restore in the desktop and phone layouts.
- [x] 1.4 Run simulation and Lab, update evidence and validate coverage.
- [ ] 1.5 Verify reviewed main and public release.

## Evidence

- Release Tests passed 102 groups. Use `--site-numbers` for camp and hall, failed placement, cancellation, demolition, restore, duplicates and a trailing counter.
- Mac scenarios `numbers`, `delay` and `chain` passed at 390×844 and 1280×720. After cancelling #2, the restored [chain](../../../captures/Economy/SiteChain.png), [orders](../../../captures/Economy/SiteOrders.png) and [list](../../../captures/Economy/SiteList.png) agree on #4. The player rejected duplicate numbers and another build. Staged completed ovens, simulated portrait, no physical phone or timed owner test.
- Village Lab replayed eight Normal starts over 56 days. These and eight Hard openings matched v203 except for dawn state hashes with the new checkpoint fields. Five Lab tests passed.
