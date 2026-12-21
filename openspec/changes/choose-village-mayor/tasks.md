## 1. Mayor selection
- [x] 1.1 Cover vacancy, repeated handoffs and restore.
- [x] 1.2 Require the setup choice, remove the setting and update council and People.
- [x] 1.3 Update decisions and player guidance. Verify both layouts and the simulation.

## Evidence
The initial Mac proof failed at Manual opening because the old switch left Liv appointed. Unity 6000.3.31f1 ValleyBuild.Mac passed after the change. The focused `-valleyScenario mayor` used Toolkit submit events from Play through River Meadow, both choices and council handoffs at 390×844 and 1280×720. The manual camp waited past the first planning interval and the manual save reopened without a mayor. The desktop dialogs scenario passed. See [setup](../../../captures/ValleySetup.png), [phone selection](../../../captures/MayorChoice.png), [manual planning](../../../captures/MayorVacancy.png) and [appointed mayor](../../../captures/MayorProfile.png).

`dotnet run --project Tests -c Release` passed on .NET 8.0.416. The catalog checks, production tests and Node syntax check for Tools/screens-web.cjs passed. A physical phone and fresh WebGL rendering remain untested.

After review, removed the unused 74 units of Settings height, aligned the browser check with the four remaining rows and verified the new title and in-game layouts in both Mac player sizes. Both mayor scenarios and `node --check Tools/settings-web.cjs` passed.
