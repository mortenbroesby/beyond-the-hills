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

- [ ] 3c.i.1 Test and implement the normal roster through 32 and opt-in housing goals, including manual authority and food safeguards.
- [ ] 3c.i.2 Exercise the planner and explicit construction from ordinary starts with no free inputs. Record milestone days, food recovery, save size, replays and any stalls.
- [ ] 3c.i.3 Expose targets, supplies and skills. Check roster, tools, jobs and recovery on desktop and phone layouts.
- [ ] 3c.i.4 Compare stress performance, run Lab and simulation, record publication and remaining milestone opportunities.
