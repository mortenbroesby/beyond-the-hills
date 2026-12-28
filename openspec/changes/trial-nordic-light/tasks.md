## 1. Lighting trial
- [x] 1.1 Characterize the original view and add repeatable comparison and preference checks.
- [x] 1.2 Add switchable contact shading, sun and ambient depth.
- [x] 1.3 Add power-sensitive night light and weather detail.
- [x] 1.4 Add surface response and restrained camera effects.
- [x] 1.5 Verify time, weather, motion, outage, controls and cost. Document limits.
- [ ] 1.6 Owner review of physical device performance remains open. The owner has directed the four-group default below, superseding the proposed six-group default gate. No merge or deployment authorized.

## 2. Four default groups

- [x] 2.1 Verify missing and explicit preferences, then remove the two groups and update Settings.
- [x] 2.2 Remove the associated rendering and unused calendar query. Preserve ordinary weather, discovery, aurora and exposure.
- [x] 2.3 Verify the player, inspect phone and desktop views, measure Mac cost and record limitations.

## Four-group evidence · 28 December 2026

- Release simulation passed. ProofMac passed nordic at 390×844, 844×390 and 1280×720, dock in both phone shapes, daylight, rain, seasons, recovery and light-cost. Inspected both Lighting dialogs, dock and desktop AfterDawn. The four switches fit and controls stay anchored.
- Electric city 1280×720 per protocol below. Original median 23.17 ms and p90 30.32 ms. All four median 29.03 ms and p90 30.43 ms. Web and physical phone performance remain unverified.

## Historical six-group evidence

- Decisions 23, 26 and 27. The original player passed daylight and failed the new check at the missing Lighting action. The prior-weather assertion failed to compile before exposing the calendar query. `dotnet run --project Tests -c Release` then passed.
- Unity 6000.3.31f1, `ValleyBuild.ProofMac`, `-valleyScenario nordic` at 390×844, 844×390 and 1280×720. The comparison visits Settings, toggles the individual and combined passes without changing the serialized town, then captures Before/After Dawn, Noon, Sunset and Night. Pass1–6 isolate each group. The approved art direction remains the default.
- Inspected powered, disconnected and restored streetlights and cottage glass, cave entry and adaptation, snow, seasonal detail and the dark edge of discovery. The player checks lamp state and precipitation coverage against actual renders. The revised pass reduces warmth above windows and separates beams from morning mist. The isometric camera shows the aurora as a high, reflected wash of colour.
- Also passed `dock`, `daylight`, `rain`, `seasons`, `district`, `opening` in both phone orientations and `recovery`. The two settings panels stay in the safe area. The joystick remains at lower left at rest, through a drag and on release before and after founding.
- `-valleyScenario light-cost` on Mac at 1280×720, Electric city at night. Eight interleaved blocks, four warm-up frames then 12 measured samples per block. Original median 23.22 ms, p90 27.80 ms. All effects median 29.94 ms, p90 32.96 ms. These timings include world refresh, offscreen camera rendering and a synchronizing pixel read. They exclude UI, simulation and presentation. They are a local comparison, not a frame-rate guarantee.
- Occlusion uses soft footprints and surface shading. Shafts use a projected pattern, bloom uses neighbouring colours and water reflects nearby light through the same bounded field. These estimates avoid depth reconstruction and secondary scene cameras. Check a physical phone before choosing any default.

## 3. Village-scale contrast
- [x] 3.1 Capture the existing four groups and check new contact, sun and spill behavior in player proofs.
- [x] 3.2 Tune contact shading, sun direction and warmth, and light from occupied or active sources. Preserve Original, switches and power behavior.
- [x] 3.3 Compare the same player views, check rotations, weather and blackout, measure cost and make a phone preview.

### Village lighting checks

- The previous four-effect build failed the new doorway check. The revised player passed the gate, foundation and low-sun checks at a 37° camera angle. Captured the same views at 1280×720 before and after the lighting change. With Original selected, the dawn, noon, sunset and night captures matched byte for byte.
- Checked the four enabled groups in Electric city through a blackout and recovery. Grass remains visible in lit areas and switches back to the unlit ground during the outage. Mac player checks passed in both phone orientations, along with rain, daylight, district and seasons.
- Repeated the 1280×720 Electric city timing method above before integrating the river update. Original median 28.21 ms, p90 34.31 ms. All effects median 33.68 ms, p90 38.70 ms. This measures the combined effects against Original within one build. It does not isolate the cost of the new tuning.
- Checked the packaged WebGL preview in Chrome with touch and safe areas at 390×844 and 844×390. Switched to Original, rotated, enabled ambient shadows, restored all four effects and resumed. Physical phone review of the revised lighting remains open.
