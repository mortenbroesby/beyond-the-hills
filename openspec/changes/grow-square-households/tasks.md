## Delivery
- [x] 1. Exercise growth, consent, shortages, vacancy and full-roster recovery.
- [x] 2. Integrate the named visitors, renders, paged screens and player instructions.
- [x] 3. Run dotnet simulation, OpenSpec strict and coverage checks. Record Mac proof and remaining acceptance.

## Evidence
The original simulation failed at the second welcome. The regression now checks a waiting visitor across restore and shortage, one admission per eligible morning, sixteen unique residents plus Runa, a full supper and an actual departure followed by a vacancy refill.

- `dotnet run --project Tests -c Release` passed 77 groups. SimulationProperties passed 680 generated cases at seed 1739. All five VillageLab checks and four production tests passed.
- Rebuilt all seven new models twice with the existing Node 22 baker, three 0.174.0 and meshoptimizer 0.24.0. The output files matched byte for byte.
- Unity 6000.3.31f1 Mac player passed `-valleyScenario population` at 390×844 and 844×390. It checked the 19 rigs, housed the eight arrivals, restored Runa and recorded supper for 16 on day nine. Inspected both roster layouts and tool selection. The original `square` scenario passed at 390×844.
- Strict OpenSpec validation and cumulative coverage checked against origin/main. The scripted run supplied food and timber to isolate growth. Sustaining sixteen through winter and physical phone performance remain player acceptance questions.

## Village economy roadmap · 3c.i

- [x] 3c.i.1 Test and implement the normal roster through 32 and opt-in housing goals, including manual authority and food safeguards.
- [x] 3c.i.2 Exercise the planner and explicit construction from ordinary starts with no free inputs. Record milestone days, food recovery, save size, replays and any stalls.
- [x] 3c.i.3 Expose targets, supplies and skills. Check roster, tools, jobs and recovery on desktop and phone layouts.
- [x] 3c.i.4 Compare stress performance, run Lab and simulation and record remaining milestone opportunities.
- [x] 3c.i.5 Record automatic publication and public browser checks.

### Ordinary square comparison

Run `dotnet run --project Tests -c Release -- --growth`. Both start in River Meadow, Easy seed 7 at 09:00. Spend a spare plank at the square and set 32. Welcome available adults individually. Leave the separate birth trial off to isolate invitations. No grants, forced completion or injected residents. The manual policy checks legal sites every ten seconds and orders a second bakery at 24. In a separate run without that order, the same manual layout had 31 residents, 13 loaves and no full reserve on day 40.

| Residents | Mayor day / stored meals / bytes | Manual day / stored meals / bytes |
| --- | --- | --- |
| 12 | 9 / 3 / 278932 | 6 / 3 / 305036 |
| 16 | 13 / 2 / 313500 | 10 / 2 / 327100 |
| 24 | 21 / 1 / 368766 | 18 / 1 / 368626 |
| 32 | 29 / 1 / 410123 | 26 / 1 / 411507 |

Bytes are UTF-8 field JSON for the simulation, excluding Unity checkpoint metadata. Every milestone checks one second of identical play after restore and continues from the restored state. At 32 pause the ovens until a shortage. The mayor fed 0 of 32 on the last meal before dawn 31 and the manual valley fed 4 of 32 before dawn 28. Both fed 32 at the next supper after reopening. One layout cannot establish balance across difficulties.

The normal simulation suite covers no goal, explicit delegation, insufficient food, pending orders and visitors. Village Lab `opening.json` against 872cf20 matched all eight Hard cases across five days excluding state hashes. Replay verified all eight and five Lab tests passed. Mac `growth` starts with normal resources and saves on day 29. Both 390×844 and 1280×720 restored the last arrival as builder, paged through all homes and selected that neighbour from Runa’s tool screen. See [the goal](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/BedGoal.png) and [the final page](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FullVillage.png).

Six alternating Release `--crowd-profile` runs per build with tiered compilation disabled, 872cf20 then this branch. Median simulation day at 8 residents went from 22.95 to 23.55 ms and at 32 from 161.95 to 163.55 ms. Median 32-person p99 tick went from 102.45 to 101.70 µs. Both allocated 123928 bytes per crowded day. Each build reproduced its own state hash across all six runs. Excluded an overlapping compile and Lab run from timing comparisons. Both layouts passed families, square, population, crowd and resident-cost. Median zoom 12 pose time over 60 samples was 2.69 ms in portrait and 5.26 ms in landscape. These are CPU measurements. Full frame times, physical phone checks and usefulness of the study suggestions remain open for 3c.ii.

## 3c.ii · Food before an invitation

- [x] 1. Check mixed food, current and prospective demand, and the 31-person stall. Connect Growth to the food report.
- [x] 2. Exercise the four study suggestions and food action on both layouts. Measure rendered frame intervals and movement alongside the stress save.
- [x] 3. Record checks, limitations, roadmap and deployment evidence.

Release simulation and `--growth` passed. The 31-person check uses a snapshot of the growing settlement with 13 loaves to reproduce the earlier manual shortage. [Growth shows the three missing loaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/StalledWelcome.png). Restore the untouched settlement before welcoming the next visitor. Eight five-day Hard Village Lab openings matched f2e545e apart from state hashes. All eight replays and five Lab tests passed.

An additional temporary run of the same growth policy changed Easy to Normal in Meadow seed 7. Start at 09:00, found the hall manually or let the mayor do it, and check every ten seconds until the hall is ready with a spare plank. Run the same manual build policy during that wait after the hall is ready. Build the square and continue the comparison. The mayor reached 12/16/24/32 on days 9/13/21/33, manual on 6/10/18/26. The first short suppers during oven suspension fed 2/32 and 4/32 respectively. Both recovered on the first supper after restarting. This is exploratory evidence for one layout.

Mac `-valleyScenario growth` checks all four study destinations without starting a study and returns through Bread chain → Bread report → Growth. The long scenario exposed an unrelated fir sequence at frame 158. Restrict its three hooks to the full proof, which still drives that tree.

Both layouts passed growth, families and square. At zoom 12 around 09:00 measure 120 successive rendered Update intervals after ten warm-up frames. Advance 0.05 simulation seconds per frame. Median / p95 / max in ms:

| Mac viewport | Day 29 ordinary | Stress save |
| --- | --- | --- |
| 390×844 | 16.69 / 23.23 / 33.66 | 16.66 / 17.50 / 18.03 |
| 1280×720 | 31.42 / 33.84 / 50.02 | 26.34 / 33.67 / 34.23 |

Both layouts showed 37.8 tiles of summed foot movement and 653 pair observations below 0.42 tile in the ordinary run, versus 61.3 and zero in the fixture. Count each awake pair once per sample using foot positions. Shared route coordinates would exaggerate contact. These morning samples include proof overhead and different settlement layouts. They indicate crowding to investigate near the hall, without isolating the cost of any one route. Physical phones, other maps, full playthrough and the economic benefits of each suggested study remain unverified.

[Release v184](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50882873189) deployed 60262a9 including #158. [Public browser checks](https://github.com/mortenbroesby/beyond-the-hills/pull/159) confirmed the bed goal, bread chain, return and clear actions, plus starting and stopping the family trial, with desktop mouse and simulated portrait touch. The full growth proof remains local.

## 3c.iv · Weigh the next study

- [x] 1. Compare ordinary matched villages at four milestones. Check costs, delivery, recovery and a second map and difficulty.
- [x] 2. Show remaining prerequisite time and practical effects on Growth. Test both player layouts.
- [ ] 3. Record simulation, Lab, release checks and open tuning questions.

### Four choices from ordinary starts

`dotnet run --project Tests -c Release -- --milestones` uses seed 7, River Meadow Easy and Pine Steps Normal. Place workshops and cottages manually up to the current goal. Accept individual adults until the goal, then hold invitations and leave the family trial off. Both maps reached 12/16/24/32 on days 6/10/18/26. Each comparison branches from the same save and runs for three days. Keep the unstudied branch for subsequent expansion. A study branch builds and staffs a school, follows prerequisites and pays for the relevant buildings and orders. Each branch verifies one second of replay at the end of the first 240 simulated seconds. Each row represents a fresh choice, so earlier studies are still unlearned.

| Goal | Minimum school time at 1× | Assigned ticks, Meadow / Pine | Outcome over three days |
| --- | --- | --- | --- |
| 12 · Milling | 72 s | 1396 / 1486 | Meadow used 20 grain for 36 flour against 29 for 29. Pine used 9 for 17 against 9 for 9. All four baked 18 loaves. |
| 16 · Joinery | 120 s | 2384 / 2402 | The carpenter delivered two more beds in each valley. Controls stayed at 16. |
| 24 · Handcarts | 72 s | 1472 / 1630 | Hall first ended with 44 public logs in each valley. Default post and control ended at zero. Pine baked 34 loaves in both post branches against 40 in control. Meadow baked 38 in each. |
| 32 · Hospitality | 168 s | 3404 / 3208 | Furnishing the tavern and inviting two neighbours gave one gathering per valley. Both controls had none. All baked 48 loaves. One spare loaf is shared. No happiness bonus. |

The assignment count includes travel. The displayed study path includes outstanding prerequisites, excludes travel and building time, and falls as work is completed. All 18 branches fed every diner. The bundled building, staffing and order choices make these examples, not isolated causal estimates for the unlock alone. Other seeds, Hard growth and multi-year resilience remain tuning questions. [First choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/BedGoal.png) and [completed Joinery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/LearnedGoal.png) show the Mac player.

Release simulation and milestone comparisons passed. Village Lab matched 4d5ba75 for eight five-day Hard openings apart from state hashes. All replayed and five Lab tests passed. Mac growth, studies and families passed at 390×844 and 1280×720. The completed Joinery screen uses the existing separate stress save. Physical phone and annual tuning remain open.
