## 1. Quiet continuation
- [x] 1.1 Remove the restore notice while retaining camera, failure and explicit save behaviour.
- [x] 1.2 Render a circular close control and preserve the native action.
- [x] 1.3 Check both roles, recovery and Settings in packaged portrait, landscape and desktop.

## Verification

Decision 27 and same-build recovery. ValleyBuild.ProofMac passed mayor, meadow and scenarios at 390×844, 844×390 and 1280×720. The first size assertion compared both dimensions exactly. The final check accounts for one pixel of snapping on scaled panels, checks the rim radius and keeps the 44-unit minimum. Reran mayor at all three sizes.

Inspected TitleSettings, MayorSettings, MayorStreets, Scenarios and MeadowArrival. The circular button stays inside the top right of the frame with a centred cross and the version is visible. The last save time appears after Village continue. Neither role receives a success banner. Scenario close returns to Settings. The mobile joystick stays at the lower left and actions remain on the bottom edge. Same-build restore and foreign-build rejection passed. Explicit save and failure paths were unchanged. Storage failure injection, physical devices and Web were not tested.
