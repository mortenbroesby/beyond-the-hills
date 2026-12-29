- [x] 1. Share menu art across Village and Runa HUDs.
- [x] 2. Apply the same finish to shared play panels and actions and check state feedback.
- [x] 3. Check simulation and packaged layouts including joystick and restore.
- [ ] 4. Owner visual acceptance.

## Evidence

- Release simulation via `dotnet run --project Tests -c Release` passed including the six Easy and Normal first-hour cases, replay and checkpoint validation.
- ProofMac mayor passed at 390×844, 844×390 and 1280×720. Compared MayorStreets and MayorProfile to the earlier flat controls. All four captions fit, the main action is distinct and the Settings close icon stays round.
- ProofMac quick-village and dock passed in both phone layouts. Inspected Builds/Hour-{390,844}-dock/{Solo,Founded}{Rest,Drag,Release}. The base stays at the lower left through movement and release, clear of the right-hand actions. Checked FirstSite placement, QuickRuna and the mayor controls. The dock journey includes the foreign checkpoint guard.
- These are packaged macOS captures. Physical devices, browser and owner acceptance remain open. No gameplay, hit regions, journal art or title layout changed.

## Village toolbar

- [x] 5. Fit the selected artwork and feedback to both action counts without changing command routing.
- [x] 6. Check actual player layouts and interaction in phone and desktop framing.

- [x] 7. Check automatic distribution with four and five keys and across viewport sizes.

### Toolbar evidence · 30 December 2026

- Built with ValleyBuild.ProofMac and ran both toolbar and hillside with -valleyScenario at 390×844, 844×390 and 1280×720. All six passed. Village and Arrival show four and five evenly spaced actions respectively. No change to the map exclusion rectangle.
- VillagePress checks a picked hammer, honey face while held and Build on release. The other actions retain their navigation checks including Land. The original automated press was ignored when proof mode blocked commands, so dispatch now follows the existing SubmitButton guard.
- Physical phone, WebGL and final visual acceptance remain open. The interface change is confined to the village row.
