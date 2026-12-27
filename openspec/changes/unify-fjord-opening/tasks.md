## 1. Opening
- [x] 1.1 Replace both loading paintings and match the menu framing.
- [x] 1.2 Check portrait and landscape compositions and export paths.
- [ ] 1.3 Verify the built player on a phone.

Chrome rendered the loading template with a preview version at 390×844, 844×390 and 1440×900. Unity 6000.3.31f1 ValleyBuild.Mac succeeded. Targeted -valleyProof runs at 390×844 and 1280×720 captured the title before manual termination. See [opening captures](https://github.com/mortenbroesby/beyond-the-hills/tree/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening). The village, traveller, buttons and version remain visible. The export copies the two Editor dusk JPEGs to the existing Build URLs. A physical phone and a fresh WebGL export remain unverified.

## 2. Morning menu
- [x] 2.1 Preserve the aurora loader and match both menu paintings in daylight.
- [x] 2.2 Verify title contrast and landmarks in portrait and landscape.

## 3. Traveller continuity
- [x] 3.1 Match both wide views to the portrait traveller.
- [x] 3.2 Inspect both orientations for consistent clothing and night-only lantern.

Compared the four traveller details against the unchanged phone morning painting. ValleyBuild.Mac and targeted -valleyProof title captures passed at 390×844 and 1280×720. The phone title remained byte-identical. Chrome loader template checks at 390×844, 844×390 and 1440×900 show the lantern in the right hand. See the [updated captures](https://github.com/mortenbroesby/beyond-the-hills/tree/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening). Physical phone review remains open.

## 4. Main menu
- [x] 4.1 Remove the duplicate heading and rule. Verify both menu layouts and the unchanged loading title.

Unity ValleyBuild.Mac and the dialogs scenario passed at [390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening/TitlePhone.png) and [1280×720](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening/Title.png). Both show the controls and version without the heading. The unchanged WebGL template still includes the game title.

## 5. Lantern title
- [x] 5.1 Prepare the approved illustration and share it between the loader and menu.
- [x] 5.2 Verify web packaging and the loading title before Unity starts.
- [x] 5.3 Inspect the title, controls, landmarks and build version in portrait, short landscape and desktop layouts.

The approved lantern illustration is a 97,006-byte transparent PNG. The web art manifest supplies the same file to the loader and Unity. Count it at startup and keep the preview in the player.

Checked the night loader in Chrome with Unity held back and the morning menu in Unity 6000.3.31f1 ProofMac with `-valleyScenario dialogs` at 390×844, 844×390 and 1280×720. The sound button stays at the upper right, the lettering clears the traveller and the version stays with progress or menu controls. Added a dark offset beneath the lettering after checking the bright morning clouds. All three native scenarios, `python3 -B Tools/test-web-assets.py --browser` and `node Tools/recover-web.cjs` passed. A physical phone and a full numbered WebGL build remain unchecked.

## 6. First daylight reveal

- [x] 6.1 Cover the empty night sky, accessible name and staged day reveal in browser and player checks.
- [x] 6.2 Retire night lettering and time the first menu without replaying on return.
- [x] 6.3 Check the opening across sizes and record results and limits.
- [x] 6.4 Check a local, softly varying lantern light and steady reduced-motion alternative at phone and desktop sizes.
- [x] 6.5 Check lower portrait framing, header, fresh and saved actions, version and wide layout. Update touch journeys.

Unity 6000.3.31f1 ProofMac 810 passed interface-motion at 390×844, 844×390 and 1280×720, satin-menu at those sizes and 390×700, and recovery at 1280×720. The timing check uses 8-bit tint alpha after an intermittent exact-float failure. Inspected opening frames, fresh, trial and saved states, Settings and River Meadow. At 390×844 the scene and title move down 84 pixels and Play moves down 90 pixels. The first 390×700 attempt covered the boots. The final crop limits travel to keep them visible. The version sits below the controls and the speaker remains at top right.

Chrome captured the loader at the three main sizes. The old night mark failed the updated check. The new template passed python3 -B Tools/test-web-assets.py --browser including both audio policies and cache handling, with a temporary local timeout around browser.close after disconnect. node Tools/recover-web.cjs passed. The browser package uses a stub engine. Updated the real WebGL journeys for timing and tap positions and checked their syntax. Physical phone and combined WebGL player testing remain open. No deployment.

## 7. Tap through the opening

- [x] 7.1 Exercise pointer reveal, the following choice and the uninterrupted opening.
- [x] 7.2 Make a loaded title press complete the reveal and preserve existing actions.
- [x] 7.3 Verify the player, document results and note any limits.

Unity 6000.3.31f1 ProofMac build 811 reproduced the missing background target before implementation. The interface-motion player proof then passed at 390×844, 844×390 and 1280×720. It runs the uninterrupted opening, resets to the early landscape, presses the future Play location and sends the release to the revealed Play control. It checks full title opacity and no navigation, then exercises normal setup, return and Reduce motion. Recovery and satin-menu passed at 1280×720. The WebGL launch journey now taps the hidden Play location after splash removal and uses a separate tap for setup. Physical phone testing remains open.
