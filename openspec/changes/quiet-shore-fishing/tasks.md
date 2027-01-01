## 1. Shore interaction
- [x] 1.1 Test passive proximity and exact bank confirmation.
- [x] 1.2 Remove automatic offers and squares, match the dock and update instructions.
- [x] 1.3 Check arrival and intentional fishing in the proof player across layouts.

Decision 27. The new proximity assertion failed before the fix. Both `dotnet run --project Tests -c Release -- --banks` and the full Release suite passed afterwards.

Unity 6000.3.31f1 ProofMac, Normal River Meadow, Start as Runa, skip story. The phone scenario checked [arrival](../../../captures/QuietShore/MeadowArrival.png), then a controlled [bank selection](../../../captures/QuietShore/ReadyBank.png) and exact cast at 390×844, 844×390 and 1280×720. The dock scenario checked the lower-left stick at rest, drag and release before and after founding in both touch layouts with simulated insets. The Fish control stays in the lower-right group. No physical device or WebGL run. Owner visual acceptance remains open.
