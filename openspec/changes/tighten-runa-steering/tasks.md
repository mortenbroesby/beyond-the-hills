- [x] 1. Check direct pace, route recovery, braking and camera follow.
- [x] 2. Integrate outdoor running, stride, camera and energy layout.
- [x] 3. Verify simulation, player views, care and controls. Record limitations.

## Evidence · 26 December 2026

Decisions 08 and 27. The new distance test failed on the old pace. `dotnet run --project Tests -c Release` passed after implementation, including 1.1 flat tiles in five ticks, diagonal clamping, Shift, an 18-tick restored four-tile route, villager timing and collision. `python3 Tools/valleys.py --check` passed. Reduced motion skips the extra running pose.

Unity 6000.3.31f1, ValleyBuild.Mac. The `runa-pace` scenario passed at 390 × 844 and 844 × 390. It steers between ticks, releases, checks the rendered feet and camera after 32 frames, pans away and checks keyboard movement, walking and saving. The [running pose](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Run.png) uses the existing traveller mesh with bent elbows and a forward lean.

The `energy` proof at 390 × 844 checked [arrival](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Arrival.png), [low energy](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Low.png), care, food and rest across reload. At 844 × 390, `danger` checked [health](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Risk.png) and `dock` checked [village controls](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Village.png). These HUD captures precede the final elbow adjustment. The clock menu temporarily takes the bar’s place.

The proofs exercise handlers in the Mac player. Physical touch, WebGL and owner assessment of the new pace and bar remain open.
