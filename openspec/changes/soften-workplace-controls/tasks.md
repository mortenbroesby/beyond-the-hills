## 1. Inspector controls
- [x] 1.1 Exercise suspension, disabled staff and resumption in packaged proof.
- [x] 1.2 Generate quiet button faces and integrate painted actions without changing command dispatch.
- [x] 1.3 Match production headers and input/output layout to the approved direction.
- [x] 1.4 Review phone and desktop captures, navigation and dock. Check coverage and strict validation.
- [x] 1.5 Compare the second pass with the approved typography, proportions and framing at play size.
- [x] 1.6 Verify the portrait door, room entry and exit, absent outdoor badge and final layouts.

## Evidence
- Regenerated plates twice using node Tools/satin-menu.cjs --inspector with Playwright Core and Chrome. All three PNGs matched byte for byte.
- Built ValleyBuild.ProofMac on eaa73443 including #541. Ran -valleyScenario supplies and chain at 390×844, 844×390 and 1280×720. All passed, including disabled staff and resumption, order focus and hit handling, browsing upstream, returning, staffed orders and forge queue layout. Reviewed the separate recipe counts, painted actions and compact headers. The gallery in the PR compares both passes with the original inspectors.
- Dock passed and joystick rest, drag and release were reviewed in both phone orientations. Checked strict OpenSpec, cumulative coverage and diff whitespace. Physical phone and WebGL not tested. Owner requested portrait entry concept art before the next change.
- Owner selected the door attached to the circular portrait. After the requested right shift, leave 12 logical units clear to both text lines and fit the heading before Close. ProofMac at c3121d69 with #542 passed supplies and chain at all three sizes. Pressed Inside to enter the exact bakery and returned to the map. Asserted a 44-unit minimum and no outdoor entry. Reviewed the door on the farm, bakery, kiln and windmill, and the longer status text. Village-rooms and studies passed at 390×844, dock in both orientations. Verified the temporary gallery page and 93 images through the public URL.
