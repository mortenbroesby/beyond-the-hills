## 1. Stone Crown opening

- [x] 1.1 Isolate slow work in the first five days and record the control.
- [x] 1.2 Protect access to gates for manual and planned placement, with clear feedback. Cover the failure, fix its cause and test changing conditions and replay.
- [x] 1.3 Compare map runs, simulation, OpenSpec and player checks. Update the roadmap.
- [x] 1.4 Verify review and release.

## Opening evidence

- The gate regression failed on 30bede3. The same yard now works after removing the affected home or rotating the new one twice. The planner and player share CanPlace. A two-ended search stops on either enclosure and uses the existing walking scratch space. Cardinal steps suffice since a valid diagonal requires both flanks open.
- In a disposable Release build, 10,000 valid placement checks in the four-site fixture averaged 0.054 ms each. Normal Crown 17 days four and five took 46.65 and 26.45 seconds before, 0.20 and 0.12 after. These are local elapsed samples under concurrent load. Large remote villages and physical phones remain unmeasured.
- Village Lab winter.json with all four maps, seeds 7 and 17, Normal mayor, 56 days. The unpatched batch took about 28 minutes. Stopped the redundant baseline replay after capturing the report. With the fix, the batch took 25 seconds including build. Replay verified 8 × 56 days. All diners fed and eight beds by day four. The five-day Hard opening.json comparison still missed supper one on all eight starts then fed everyone. Only Crown 17 changed in either comparison. Used an identical simulation and Lab source copy while the baseline ran. All five Lab unit tests passed.
- dotnet run --project Tests -c Release passed 93 groups. Mac access, stoneplots and orientation passed at 390×844 and 1280×720. The staged occupied homes showed a blocked plan, rotation, confirmation and same-build recovery. See [warning](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/BlockedDoor.png) and [passage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OpenPassage.png).
- Next compare actual nearby and distant deliveries with equal staffing. Neither the Hard opening nor owner pacing is accepted here.

[Review and public checks](https://github.com/mortenbroesby/beyond-the-hills/pull/170) on v195, 1516729. Physical phone remains untested.
