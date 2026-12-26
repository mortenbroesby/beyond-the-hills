- [x] 1. Compare outdoor steering, personal routes, precision, collisions, saved progress and worker timing.
- [x] 2. Integrate outdoor running, walking input and quicker strides. Preserve existing controls.
- [x] 3. Check simulation and player behaviour, update controls and record evidence and limitations.

## Evidence · 26 December 2026

Decisions 08 and 27. [RunaPaceChecks](../../../Tests/RunaPaceChecks.cs) initially failed to compile against missing walk input. Passed the full Release suite with `dotnet run --project Tests -c Release` and `python3 Tools/valleys.py --check`. The same flat tile costs five ticks running and nine walking. Steering normalises diagonals. A restored four-tile route takes twenty ticks total. A guided ordinary villager still takes nine ticks for one tile.

Unity 6000.3.31f1 Mac build on base ad4657c, scenario `runa-pace` at 1280 × 720 and 390 × 844. The first scripted 0.45 second interval covered eight ninths of a tile. The proof now checks elapsed ticks directly and advances just inside the intended tick boundary. Both runs passed full stick, keyboard direction, Shift pace, releasing and saving without spending. The proof calls the steering and keyboard handlers. Physical touch, physical key events, WebGL and owner feel remain unverified. Keep the existing rig and tune the five-tick pace after owner feedback.
