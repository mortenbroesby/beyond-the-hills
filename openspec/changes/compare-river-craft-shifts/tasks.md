## 1. Compare workshops

- [x] 1.1 Test actual production, aggregate shifts, absence, delays and recovery.
- [x] 1.2 Implement read-only comparison and navigation in Trades.
- [x] 1.3 Check both layouts, choice and explicit switching.
- [x] 1.4 Compare delivery trials, Lab and simulation, record evidence and validate.
- [x] 1.5 Verify reviewed main and public release. [#183](https://github.com/mortenbroesby/beyond-the-hills/pull/183) shipped in v208.

## Evidence

- Release Tests passed 102 groups. Use `--river-crafts` for weighted time, missing sites, demolition, closed day recovery and matched 1,000-tick trials (60 seconds at 1×). Each pair starts from the same learned valley on the same plot. A supplied quarry went from ten delivered stones to sixteen with Stonecutters, with seventeen produced. Twelve logs let a sawmill go from sixteen delivered planks to twenty-four with Millwrights. Without logs both delivered zero. These prepared results depend on distance and supplies.
- Mac craftwork and rivercraft passed at 390×844 and 1280×720. Review the [missing logs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CraftWait.png), [restored supply](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CraftSupplied.png) and [closed day](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CraftYesterday.png). Selecting the other card only inspects the alternative. The separate choice switched crafts after dawn.
- Eight Normal 56-day Village Lab starts with replay and eight Hard openings matched v207 exactly. Five Lab tests passed. Current workshop observations exclude removed sites. A day's totals can span a change of craft. Physical phone and owner choice remain open.
