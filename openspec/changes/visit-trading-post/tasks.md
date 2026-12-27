- [x] 1. Test access on every map, capacity, reserves, rates, recruitment, work exclusion, trips and restore.
- [x] 2. Implement the post, exchange and persistent independent guest.
- [x] 3. Connect directions, world selection, trading, recruitment, control and expedition UI.
- [x] 4. Verify Release tests, strict specs, coverage and Mac player visits in both orientations. Update design and player guide.
- [ ] 5. Play on a physical phone and assess long-term prices and hero identity.
- [x] 6. Review direct gate access, singular balance and the hero portrait after restore.

## Evidence at a152a0f

- `dotnet run --project Tests -c Release` passed 45 groups. All four starting banks supported a visit, trading, recruitment and hero orders. A separate logging settlement started without stone, produced planks, sold two, bought two stone and completed a windmill without mining. Checked remote refusal, standing off-centre, reserves, empty funds, price spreads, full storage, identity, control changes, same-build recovery and independent supper.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `ValleyBuild.Mac` and `-valleyProof` logged “VALLEY trading post, coins, hero and lodging passed” and “VALLEY PASS 56” at 844×390 and 390×844. Checked projected selection at four bearings and reviewed the [post](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TradingPost.png), [price board](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PostPrices.png), [Runa after reload](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Runa.png) and [adventure orders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroOrders.png).
- `openspec validate --all --strict` passed 45 items. Cumulative `python3 Tools/check-openspec.py origin/main` and `python3 Tools/valleys.py --check` passed. [PR #44](https://github.com/mortenbroesby/beyond-the-hills/pull/44) records integration.
- Mac automation exercises gameplay handlers. Actual phone taps, WebGL behaviour and long-term balance remain open. Can a player discover Runa through More, remember how to find her again and fund a second workshop through trade?
- [x] 7. Reproduce the bridge assignment with only Runa available, keep her available for trips and check normal bridge staffing.

## Integration and bridge follow-up

With furnished stores integrated at 48a5320, Mac proofs at 844×390 and 390×844 both logged “VALLEY PASS 56” for the rooms and hero journeys. The subsequent simulation-only bridge regression failed with Runa as the sole available builder. After excluding adventurers from bridge work, all 46 Release groups passed, including leaving the plank in stock and staffing the bridge when villagers return. The Mac captures precede this predicate change.
