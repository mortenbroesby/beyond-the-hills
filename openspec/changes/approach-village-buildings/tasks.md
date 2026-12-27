## 1. Access and verification

- [x] 1.1 Test all building types, near and far approaches, storage, timber, cabin and trade boundaries.
- [x] 1.2 Implement explicit nearby entry and merchant visits while preserving travel and existing fittings.
- [x] 1.3 Verify both phone layouts, simulation, strict OpenSpec and cumulative coverage. Update player guidance and evidence.

## Evidence

On fffcfc3 after integrating #96, `dotnet run --project Tests -c Release` passed 66 groups. All 18 types accept entry at (1.5, −2) relative to the centre and reject (1.51, −2). Tests include two nearby sites, travel and removal, workshop chest access, side-on timber pickup and delivery, cabin and post access, and trading across map choices.

Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `-executeMethod ValleyBuild.Mac`, `-valleyScenario nearby` passed at 390×844 and 844×390. Runa stops two tiles across and one down, sees [Enter Carpenter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/NearbyDoor.png), picks the shop, builds a [public chest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/WorkshopInside.png), exits at the same spot and restores the chest from a checkpoint. At the [exchange](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/NearbyExchange.png), the [merchant](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MerchantInside.png) opens trade from inside the room.

`openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed. The new workplaces share the existing floor plan. Physical phone comfort and live web play remain unverified. Check whether 2½ tiles feels natural in dense rows on a phone.

After integrating #98, the test selects the carpenter and submits the actual Enter inspector button. Both the nearby scenario and full Mac run passed at both sizes, including harvest, movement, room storage, sleep, save recovery, the cabin and trading. All 66 Release groups passed. Compared Assets and Tests on 2d9cd97 to the tested tree with no differences.

- [x] 1.4 Exercise the workplace page, return and entry without changing roles.

After review, repeated nearby at both sizes. The test submits Workplace, checks Suspend while still guiding Runa, goes back, and submits Enter for the same carpenter.
