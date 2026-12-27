## Delivery
- [x] 1. Test a no-kill approach, narrow walls, voluntary wager, restore and payout.
- [x] 2. Connect both routes and update rendering, navigation, hints and decisions.
- [x] 3. Shape the troll and regenerate and check both calls.
- [x] 4. Verify packaged approaches, ordinary fights and boss checkpoints.
- [ ] 5. Owner reviews atmosphere, sound and route readability.

## Verification
- Base 43ec4c9. The added route first failed at the outer gallery. The full .NET 8 suite passed with `dotnet run --project Tests -c Release --no-restore`, including no kills, pass walls, challenge recovery, withdrawal and the safe payout.
- Unity 6000.3.31f1 ValleyBuild.Mac passed. Packaged `warden-pass` at 390×844 and 844×390 reached the [pass](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/WardenPass.png) and hall in [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/WardenHall.png) and [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/WardenHallWide.png) with full health, then confirmed the wager and restored paused. The first approach hid Runa behind the boss. Lengthened the passage and shifted the exit.
- Packaged `troll-cave` passed both orientations and `vault` passed portrait, including both calls, guard, counters, wager, restored fight and defeat. Check the [ordinary troll](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MossTroll.png).
- Listened to the [growl](../../../Assets/Resources/TrollGrowl.wav) and [chitter](../../../Assets/Resources/SpiderHiss.wav). Two runs of `python3 Tools/cave_calls.py` produced identical audio, with 0.68 s and 0.76 s calls within the 0.70 s and 0.80 s warnings. Peak magnitudes 19702 and 17343 in 16-bit PCM.
- WebGL and physical phones untested. Owner review remains open for mood and route readability.
