## Delivery
- [x] 1. Test timing, lingering venom, restore and hall return from both entrances.
- [x] 2. Implement attack windows, venom, feedback, defeat and guide.
- [x] 3. Verify simulation and packaged cave on portrait and landscape.
- [ ] 4. Owner playtest sound balance and timing.

## Verification on c04725e with this change

- The new defeat assertion failed before implementation. The focused cave test and `dotnet run --project Tests -c Release` now pass. All maps and difficulties cover both entrances. Stationary venom costs 16 on impact plus two ticks of 8. Leaving the patch avoids both ticks. The warden victory test evades twice and counters twice.
- Locked SimulationProperties (1739), valleys and production checks, production tests and VillageLab passed.
- Unity 6000.3.31f1 ValleyBuild.Mac passed. Packaged vault passed at 390×844 and 844×390 including four named audio clips, [pool](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VenomPool.png), paused restore and [return with four ore](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveReturn.png). The supply camp occupies the hall site before construction. Test the gate coordinates since the room cannot be entered until complete. Packaged troll-cave and map-dungeon passed. Recovery rejected a foreign build and restored the current save.
- No WebGL or device acceptance. Listen for the difference between the rising club snarl and two-part quake roar on phone speakers. Are the second escape and short counter window readable with sound muted?
- Full Mac player proof passed at 6aa2dde. After integrating the new work menu from 89c37e0, rebuilt and reran both vault orientations at 4a2db85 and refreshed the return capture.
