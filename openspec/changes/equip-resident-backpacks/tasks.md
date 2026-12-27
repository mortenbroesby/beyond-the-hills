## Tasks

- [x] 1. Test and replace capacity, stacking, tool ownership, slot operations, work and hall accounting.
- [x] 2. Integrate checkpoint validation and prove handoffs, recovery, exchange and departure.
- [x] 3. Implement backpack, hall transfers, crafting, resident hotbar and keyboard, mouse and touch interaction.
- [x] 4. Verify simulation and player flows, update decision notes and controls with evidence.
- [ ] 5. Owner playtest of slot density and balance.

## Verification · 20 December 2026

- `dotnet run --project Tests -c Release` passed all 32 groups including full packs, partial stacks, fresh seed accounting, transfers, equipment and departure.
- Unity 6000.3.31f1 macOS player with `-valleyProof` passed at 1280×720 and 390×844. Cases 352–355 exercise the [quick slots](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuickSlots.png), [desktop pack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Pack.png), [phone grid](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BackpackPhone.png), [stores](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PackStores.png), upgraded tools, deposit, checkpoint recovery and role changes. The proof uses staged supplies for these captures.
- `ValleyBuild.Web` 1.0.4101 in Chrome at 1000×660 with mouse and keyboard and 390×844 with touch emulation. Checked versioned loading, Pine Steps on Easy, taking three logs, splitting off one, moving it, returning goods, confirming deposit and crafting an axe. Selected slot 1 by keyboard and tap. With hints off, found seeds, planted and harvested one grain into slot 2 with the axe still equipped in slot 1. Both runs finished without browser errors.
- Reproduce the original tool sheet by rendering Tools/PackTools.svg at 512×128 on a transparent background in Chromium. Physical phones and Windows remain untested. Does the first row feel comfortable to tap during play, and how often should carrying capacity send you home?
