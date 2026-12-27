## 1. In-world feedback
- [x] 1.1 Model growth and a bound sheaf, remove the replaced flat views and check all bearings.
- [x] 1.2 Animate successful work briefly and preserve reduced motion and steering.
- [x] 1.3 Make soil, blocked squares and growing crops readable.

## 2. Context and repetition
- [x] 2.1 Show contextual actions, progress and actual outcomes without opening the portrait.
- [x] 2.2 Preview a free adjacent square, reconfirm cost and protect cancellation.
- [x] 2.3 Exercise delivery, pack, depleted seeds, interruption, restore and guided play.

## 3. Playtest
- [x] 3.1 Inspect packaged captures and revise the trial.
- [x] 3.2 Complete a tips-off harvest with portrait touch and mouse in WebGL. Check version and controls.
- [x] 3.4 Verify live ripening and a separate one-grain handoff from the map.
- [x] 3.5 Check turning with an active target and picking a projected wheat head at all bearings.
- [x] 3.6 Compare reverse selection and cancellation around the hall, with young and ripe targets.
- [x] 3.7 Compare the birch obstruction on touch before and after the foliage pass. Verify the packaged player and WebGL.
- [ ] 3.3 Review feel, visual direction and next action with the owner before adoption.

## Evidence · Decisions 08, 11, 20, 26 and 27

The original [pair](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentPair.png) blended into the grass. The new packaged Mac player shows [planting](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldShoot.png), [ripe ears behind the hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldTurn1.png) and [the carried sheaf](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldLoad.png). The proof stages the bend for inspection. These screenshots do not establish how the timing feels in play.

- Ran the new adjacent-bed check against the earlier player at `a05757a`. It chose (-3, 3) after planting (-1, 4). The revised player requires a free side neighbour in this case and checks the balance before confirmation.
- `dotnet run --project Tests -c Release` passed 21 groups. The simulation, clock, stock and save format are unchanged.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh` with `-executeMethod ValleyBuild.Mac`, then the packaged game with `-valleyProof "$PWD/Builds/Proof"` reported `VALLEY PASS`. Includes the guided journey, same-build restore, foreign-build rejection, four bearings, steering cancellation, ear picking, reduced motion, two beds, immature grain, full pack, empty seeds and remote or duplicate transfer rejection.
- The first inspection rendered waiting grain as blocked. A green rim now follows live growth, turning gold when the actions unlock. The reverse view exposed roof tiles covering the second bed. The hall now opens around a valid preview or inspected crop until the selection clears.
- Clean Unity export via `ValleyBuild.Web`, served over LAN. Chrome on macOS with Playwright, tips off. At 390×844, touch steering interrupted a confirmed walk with six seeds intact. [Sow next](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenNext.png) previewed a second square with five left. Two plants left four. Turning during inspection, closing and reopening kept the crop intact. [To hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenCarry.png) returned the balance to five.
- At 1000×660, mouse and Q/E also retained the target. Watched green shoots become [ripe](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenRipe.png) without reselecting. Packed one and walked home. [Arrival](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenOffer.png) kept four seeds and the grain. [Giving one](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenGift.png) produced the receipt and five seeds. Both runs showed v1.0 at load, menu and Settings, with no browser errors.
- Open review asks whether a second bed is tempting and whether players can distinguish keeping grain from sending it home. Physical phones, Windows and listening tests remain unverified.

## Foreground retest

Compare the same touch turn [before](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenBirchBefore.png) and [after](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenBirchAfter.png). Marta’s cap and shoulders are visible through the near branches. Closing the menu removed the bed outline while keeping Marta visible. With the crop selected again, resized the viewport to [844×390 and turned](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenLandscape.png), then returned to [390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GardenPortrait.png). The countdown continued on the same square. The smaller landscape controls need a physical thumb test. Rebuilt Mac and clean WebGL players. Mac reported `VALLEY PASS` again.
