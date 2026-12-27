## Delivery
- [x] 1. Test and implement crews, loans, interruption and additive work.
- [x] 2. Test storage limits, warehouses and overflow.
- [x] 3. Add crew and storage controls, crates, warehouse model and hand animation.
- [x] 4. Verify saves, both player orientations and record limits in the manual.

## Evidence

At `67f180b`, including backpack PR #17, `dotnet run --project Tests --no-restore -c Release` passed 33 groups. Crew size changes speed with one material bill. Tests cover pickup before 63 travel ticks, an equipped iron axe surviving a loan, takeover, cancellation, suspension, salvage, a full quarry restarting and spending surplus after demolition.

Unity 6000.3.31f1 via `Tools/unity-batch.sh` with `-executeMethod ValleyBuild.Mac`, then the packaged player with `-valleyProof` at 1280×720 and 390×844, logged VALLEY PASS in both orientations. Cases 390–394 cover pickup, live loans, pause, recovery and warehouse construction with one extra plank supplied by the fixture. The suite also rejects foreign builds. The publisher merge at `dff16e4` left game sources and tests unchanged.

See [pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ToolPickup.jpg), [crew](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HammerStrike.png), [stores](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CrewGoods.png) and [warehouse](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Warehouse.jpg). Physical phone playtesting is open. Check whether the time saved by a third worker is worth pulling them away from a workshop.
