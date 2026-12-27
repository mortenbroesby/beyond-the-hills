- [x] 1. Check elapsed time, automatic founding, manual founding, handoff and cottage spacing.
- [x] 2. Slow the clock, defer founding, update forecasts and separate cottage sites.
- [x] 3. Check growth and food across maps and modes, run the packaged proof and document the new pacing.
- [x] 4. Check roomy and constrained choices for all steward projects, inspect the clearing and compare seeded outcomes.

## Tuning evidence for decisions 11 and 27–29

- `dotnet run --project Tests -c Release` passed 49 groups after integrating #57. This includes timing, save recovery, manual founding, automatic placement in both roomy and constrained yards, and sustained growth.
- Compared unattended Relaxed starts over four days (960 simulation seconds) with seeds 0–5 on each of four maps at all three difficulties. All 72 ended with eight residents, eight beds and the bakery recipe. Mean nearest gap between 3×3 yards rose from 1.04 to 1.53 tiles. For cottages measured against other cottages it rose from 2.97 to 3.26. Each valley contributes equally, using the larger axis distance between centres minus three.
- Meals served changed from 760 to 766 on Easy, 764 to 742 on Normal and 574 to 548 on Hard. Watch whether longer deliveries make early suppers too tight, especially on Hard, and whether 42 seconds gives enough time to explore.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` passed at 1280×720 and 390×844 before integrating #57. See the [clearing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/NormalCamp.png), [portrait countdown](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitCamp.png), [early fishing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HardFishing.png) and [day three](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Growth.png). WebGL and physical phones remain untested here.
