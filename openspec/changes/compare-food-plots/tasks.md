## 1. River farms and food neighbours

- [x] 1.1 Characterise rotated beds, open chain links, matched growth, winter, care, harvest and replay.
- [x] 1.2 Include hall distance after the matched delivery trial. Implement shared geography, growth, countdown, placement and expansion feedback.
- [x] 1.3 Run simulation, Village Lab and both player sizes. Validate scope, record evidence and update roadmap.
- [x] 1.4 Review and [v193 browser verification](https://github.com/mortenbroesby/beyond-the-hills/pull/168) on desktop and emulated phone.

## Stage 6a.ii evidence

- `dotnet run --project Tests -c Release` passed 91 groups. Use `-- --foodsoil` for the targeted trial. Easy Meadow seed 7, plot (5,4), facings 1 and 3. Before the change both reached care at 119 ticks. The fertile bed now reaches it at 96 and standard soil remains at 119. A separate delivery trial starting with a completed farm, one seed and the same two appointed workers measured first grain in public stores on ticks 500 and 565 respectively. The fertile orientation has the longer walk. This is a first delivery comparison, not a long-term yield estimate.
- Checked mixed expansion, reversed corners, two-step clamping, barley, both calendar lengths, winter and thaw countdown, save replay, inactive links and rotated gates. Village Lab winter.json across Meadow and Pine, seeds 7 and 17, matched the four 56-day histories from 6a.i excluding hashes. Four replays and five Lab tests passed. Default runs do not isolate river farming.
- ValleyBuild.Mac scenarios soil, fields, seasons and timber at 390×844 and 1280×720. [Inland](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/InlandBeds.png) and [river](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverBeds.png) at the same plot. Checked extension, door distance, construction, reload, bridge warning, cancellation and Runa handoff. Physical phone and owner tuning remain open.
