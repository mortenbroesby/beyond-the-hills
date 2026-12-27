## 1. River Meadow
- [x] 1.1 Build the power demo and stress scenario from a founded meadow and verify residents, production and land use.
- [x] 1.2 Exercise role switching, Retry and protected saves across all three scenarios and inspect phone and desktop layouts.

## Evidence

- Release simulation suite (`dotnet run --project Tests -c Release`) passed. All twelve orders finish within 120 simulated seconds. Confirmed berry delivery before supper, grain production, powered boards and gears, and battery charging.
- Unity 6000.3.31f1 Mac player, `-valleyScenario scenarios` passed at 390×844, 844×390 and 1280×800. Entered all three from title Settings, switched to Runa and back, retried a checkpoint, continued production and returned to the protected ordinary save. Checked the clock and journal group, bottom toolbar and lower-left phone joystick at rest.
- [Portrait dock](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scenarios/Runa.png), [landscape load](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scenarios/Rush.png), [desktop grid](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scenarios/Electric.png). No input geometry changes. Physical phone, live rotation, drag and WebGL were not retested.
