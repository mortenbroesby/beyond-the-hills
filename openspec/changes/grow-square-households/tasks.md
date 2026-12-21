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
