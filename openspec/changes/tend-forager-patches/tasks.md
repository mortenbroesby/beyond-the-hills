## Forager trial

- [x] 1. Test assignment, visits, growth, delivery, interruption, recovery and meals.
- [x] 2. Integrate the hut, scheduling and food economy.
- [x] 3. Expose the small model, bushes, roles and supper on phone and desktop.
- [x] 4. Verify OpenSpec, simulation and player checks and record limits.
- [x] 5. Exercise shared garden and farm rotation, personal override and seed conservation.
- [x] 6. Check hut storage, Post collection, fallback and exactly one supper credit.
- [x] 7. Check empty counter and pending pickup in both player orientations.

`dotnet run --project Tests -c Release` exercises real walks on two beds, garden interruption, grain and seed custody, exclusive staffing, named replacement, recovery, removal, meals and the handoff with and without a Post. On day three the hauler sleeps through a late pickup and collects after dawn. `python3 Tools/production.py --check` and all four catalog tests passed.

The full Mac player proof passed at 390 × 844 and 1280 × 720. After correcting the counter, the rebuilt player passed `-valleyScenario forager` at both sizes. Compare [an empty stand](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Forager.png), [a restored trip](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BerryPatch.png) and [one basket waiting](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HutPickup.png). The inspector overlays the centre of the wider view. Close it to watch the picker. Physical phone input and long-term food balance still need playtesting.

`openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed. The owner can judge whether one automatic garden errand at a time gives enough activity alongside separate farm and hut tasks.

- [x] 8. Reduce the hut exterior and compare the same view before and after, including basket pickup in portrait and landscape.

Mac player `forager` passed before and after at 390×844 and 844×390. Compare the waiting basket [before](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/HutBefore.png) and [after](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/HutAfter.png) at the same camera and clock. The portrait `building-taps` scenario passed. Physical phone acceptance remains open.

- [x] 9. Reserve painted orders, preserve automatic bushes, plant on arrival and test range, growth, storage and recovery.
- [x] 10. Add the hut brush and circle, verify both orientations and update guidance.

Release ForagerChecks exercises atomic rejection, boundary distance, restored travel, growth, three additional starter bushes and delivery. Mac player forager and fields passed at 390×844 and 844×390. See [the hut](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/PaintBushes.png), [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/BushPlan.png) and [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/BushWide.png). Physical touch remains open.
