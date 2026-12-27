- [x] 1. Exercise bypass, ranged attacks, reward custody, challenge outcomes and same-build recovery.
- [x] 2. Add enemies, light, warning feedback and the explicit chest choice.
- [x] 3. Check simulation and Mac player views at phone and desktop sizes and update the guide.

## Evidence

- Decisions 04, 08 and 27. The starting cave contained two identical trolls and a 12-coin chest. The five-encounter check failed on that baseline. `dotnet run --project Tests -c Release` now passes 79 checks including a spider bypass, blocking venom, a single bounty, an interrupted attack, cancellation of tap movement on guard, dodging the quake, parrying the club, safe and doubled claims, retreat, defeat and checkpoint validation.
- Unity 6000.3.31f1 Mac player. Both `-valleyScenario troll-cave` and `-valleyScenario vault` passed at 1280×720 and 390×844. Used the bound Take 12, Challenge, Cancel and Risk 6 buttons. Reloaded the quake paused and retreated with 6 coins left in the chest. Verified the wager text is visible before accepting.
- [Spider](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveSpider.png), [portrait offer](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultOffer.png), [warden](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VaultQuake.png), [spring](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveSpring.png) and [player guide](../../../README.md#the-troll-cave).
- The art retains the existing isometric projection and cast. This is a fixed map with two optional spider bounties and one challenge. The 3-coin bounties and 12/24/6 chest amounts are tuning choices. Test whether a first-time phone player can recognise the dodge-only attack. No physical touch or live WebGL playtest yet.
