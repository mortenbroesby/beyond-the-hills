- [x] 1.1 Exercise both fresh starts and the handoff to Runa in the player.
- [x] 1.2 Open in Village at 09:00 and update setup, examples and captures.
- [x] 1.3 Verify restore, simulation, both player orientations, strict validation and coverage.
- [x] 1.4 Verify cottage sleep at 07:00 or later, same-morning sleep, winter sunrise and cancellation.

## Evidence

- Decisions 01, 03 and 28. Mac `-valleyScenario mayor` exercised both setup buttons, the Runa switch and saved planning choice at 844×390 and 390×844. [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageMorning.png) and [portrait view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageMorningPhone.png).
- `dotnet run --project Tests -c Release` passed 76 groups. Coverage includes 07:00 after midnight, 08:00 after a 04:00 winter bedtime, sleeping at the cutoff and overnight construction. The gear exchange replay uses its original 09:00–15:00 window independently of the clock label.
- Mac `-valleyScenario daylight` passed both sizes including pause, role and clock restore. The full landscape replay passed cancellation, [sleep confirmation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SleepPrompt.png), wake at 07:00, chest access and safe exit. Additional replay results are recorded in the PR.
- `openspec validate --all --strict` passed 95 items and `python3 Tools/check-openspec.py origin/main` passed. Physical phone and WebGL checks remain open. Check the first view and sleep prompt on device.
