## 1. Town
- [x] 1.1 Test and implement two beds, labour, priorities and seed accounting.
- [x] 1.2 Test and implement discovery, bread custody, daily choice and restore.
- [x] 1.3 Check later crops, reset at dawn and a real trading opportunity under load.
## 2. Village
- [x] 2.1 Show beds, work order, keeper and offering in the world and inspectors.
- [x] 2.2 Verify simulation and Mac player journeys, update manual and evidence.
- [ ] 2.3 Owner playtest for balance and visibility on phone.

## Evidence

Based on `90db508`, decisions 06, 12, 19, 20, 25–27 and 30. The session responsible for the role switch owns the home screen and map controls. This change uses the site inspector.

- `dotnet run --project Tests -c Release` passed. Checked competing sowing and harvest orders, care, demolition, carrier interruption, same-build replay, daily gifts, hunger and the automated bread chain.
- `Tools/unity-batch.sh` with `ValleyBuild.Mac`, then the packaged game with `-valleyProof` at 1280 × 720 and 390 × 844 passed. Checked all four bearings at the bridge, offering in transit after restore, far bank in frame, personal garden, iron handoff, same-build recovery and foreign-build rejection.
- Inspect [farm](../../../captures/VillageFields.png), [keeper](../../../captures/RiverKeeper.png), [far bank](../../../captures/FarSight.png), [portrait farm](../../../captures/PortraitFields.png) and [portrait keeper](../../../captures/PortraitKeeper.png). The painted farmhouse includes decorative grain. Live grain sits on the apron and yields to roads. The inspector always reports both beds.
- Next playtest on a physical phone. Can a player see which bed needs care, find the keeper from the hall, and judge when a loaf is worth spending? Leave acceptance open.
