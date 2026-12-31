# The first half hour in River Meadow

Each route starts at **Play → River Meadow → Normal** with hints off. Neither opening requires a quest. The player can leave a letter unread, skip founding or spend the morning running a workplace.

## Two trips home

**Start as Runa.** Cook at the campfire, sleep, cut a fir, share fish with Signe and found the village. Take her letter to Nils, recover the hub and spend a personal log on the wheel. Accept the first sack, agree to mill again and bring village grain for another. Reload mid-grind. At completion Runa can start helping the village fish. Choose **Take over**, then **Journal → River lamp → Mill story** to collect the waiting sack. Tell Signe, take the flour home and reload. The hall now has two flour and the next mill trip is available.

**Start with a village.** Choose **I’ll build → Plan woodcutter → Build here**. Close the site inspector to expose Runa’s tab. Follow the Reedbank rumour from the journal. Start a cast and stop before catching anything. Meet the Netters, learn the knot, reload and cast again from the same place. At skill zero the initial timer fell from 160 to 140 ticks, saving 20 ticks. That was 1.2 seconds at 1× in the recorded build. The catch stayed with Runa until she reached the hall. The yard went from a new order to three stored logs while she was away. The hall reported two fish in total.

## Leave the stories alone

**Quiet camp.** Sleep by the fire, pack up, cut a fir and continue from a day-two checkpoint. Catch another fish. The invitation is unsent and Signe has no promise.

**Quiet yard.** Order the woodcutter and let the village run to dawn. After supper and reload, put off Signe’s letter and bring home a fish without visiting Reedbank. Runa reached skill three through automatic work. Her 100-tick cast uses that experience, so the comparison for the knot uses the two skill-zero casts above.

| Player view | 1280×720 | 390×844 | 844×390 |
| --- | --- | --- | --- |
| Automatic fishing at the mill | [Desktop](Ready.jpg) | [Portrait](Ready390.jpg) | [Landscape](Ready844.jpg) |
| Collect after taking over | [Desktop](Collect.jpg) | [Portrait](Collect390.jpg) | [Landscape](Collect844.jpg) |
| Offer to repeat the run | [Desktop](Partner.jpg) | [Portrait](Partner390.jpg) | [Landscape](Partner844.jpg) |
| Commission a woodcutter | [Desktop](Order.jpg) | [Portrait](Order390.jpg) | [Landscape](Order844.jpg) |
| Choose the knot | [Desktop](Lesson.jpg) | [Portrait](Lesson390.jpg) | [Landscape](Lesson844.jpg) |
| Cast after learning | [Desktop](Cast.jpg) | [Portrait](Cast390.jpg) | [Landscape](Cast844.jpg) |
| Check the timber rack | [Desktop](Delivery.jpg) | [Portrait](Delivery390.jpg) | [Landscape](Delivery844.jpg) |
| Read the fish count | [Desktop](Return.jpg) | [Portrait](Return390.jpg) | [Landscape](Return844.jpg) |
| Leave Signe’s letter for later | [Desktop](Dawn.jpg) | [Portrait](Dawn390.jpg) | [Landscape](Dawn844.jpg) |
| Keep camping with a fresh fish | [Desktop](Morning.jpg) | [Portrait](Morning390.jpg) | [Landscape](Morning844.jpg) |

## Timing and limits

These Unity 6000.3.31f1 ProofMac recordings come from [#679](https://github.com/mortenbroesby/beyond-the-hills/pull/679). The [trial](../../Assets/Play/Proof/TimedOpeningProof.cs) measures elapsed seconds from Play using the player’s real-time clock. It advances the simulation in batches and submits controls automatically. The 1× column includes skipped sleep and uses the recorded clock rate of 5/6. For a replay, divide the new tick count by `20 × SimulationClock.ClockRate` from [the build under test](../../Assets/Simulation/SimulationClock.cs). Neither measurement predicts how long a new player will spend reading, deciding or finding controls.

| Scenario | Desktop elapsed | Portrait elapsed | Landscape elapsed | Ticks | Recorded 1× seconds |
| --- | ---: | ---: | ---: | ---: | ---: |
| `opening-mill` | 7.67 | 7.46 | 7.46 | 6,419 | 385.14 |
| `opening-knot` | 6.75 | 6.37 | 6.48 | 888 | 53.28 |
| `quiet-yard` | 3.73 | 3.56 | 3.63 | 3,807 | 228.42 |
| `quiet-camp` | 2.80 | 2.80 | 2.77 | 5,081 | 304.86 |

The Mac windows use automated submissions, the ordinary role tab, a simulation destination for the shelter approach and direct camera framing for inspection. The solo route skips the opening film. Each run uses the ordinary settlement draw and starting stock. No fixture grants, artificial pack filling, simulated human reactions or gameplay deadline. Hardware touch and Web were outside this run.
