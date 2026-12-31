# The first half hour in River Meadow

Each route starts at **Play → River Meadow → Normal** with hints off. Neither opening requires a quest. The player can leave a letter unread, skip founding or spend the morning running a workplace.

## Two trips home

**Start as Runa.** Cook at the campfire, sleep, cut a fir, share fish with Signe and found the village. Take her letter to Nils, recover the hub and spend a personal log on the wheel. Accept the first sack, agree to mill again and bring village grain for another. Reload mid-grind. Runa waits at the mill. Choose **Journal → River lamp → Mill story** to collect the waiting sack. Tell Signe, take the flour home and reload. The hall now has two flour and the next mill trip is available.

**Start with a village.** Choose **I’ll build → Plan woodcutter → Build here**. Close the site inspector to expose Runa’s tab. Follow the Reedbank rumour from the journal. Start a cast and stop before catching anything. Meet the Netters, learn the knot, reload and cast again from the same place. At skill zero the initial timer fell from 160 to 140 ticks, saving 20 ticks. That saves 3.5 seconds at the fourteen-minute pace. Earlier builds saved 1.8 seconds at 90 ms per tick and 1.2 seconds at 60 ms. The catch stayed with Runa until she reached the hall. The yard went from a new order to three stored logs while she was away. The hall reported two fish in total.

## Leave the stories alone

**Quiet camp.** Sleep by the fire, pack up, cut a fir and continue from a day-two checkpoint. Catch another fish. The invitation is unsent and Signe has no promise.

**Quiet yard.** Order the woodcutter and let the village run to dawn. Reload at 07:00, put off Signe’s letter and select Runa. She is already carrying a fish. Try **Fish once**, let her finish the delivery, then ask again. Bring another fish home without visiting Reedbank. Runa reached skill three through automatic work. Her 100-tick cast uses that experience, so the comparison for the knot uses the two skill-zero casts above.

| Player view | 1280×720 | 390×844 | 844×390 |
| --- | --- | --- | --- |
| Wait for the flour at the mill | [Desktop](Ready.jpg) | [Portrait](Ready390.jpg) | [Landscape](Ready844.jpg) |
| Collect the second sack | [Desktop](Collect.jpg) | [Portrait](Collect390.jpg) | [Landscape](Collect844.jpg) |
| Offer to repeat the run | [Desktop](Partner.jpg) | [Portrait](Partner390.jpg) | [Landscape](Partner844.jpg) |
| Commission a woodcutter | [Desktop](Order.jpg) | [Portrait](Order390.jpg) | [Landscape](Order844.jpg) |
| Choose the knot | [Desktop](Lesson.jpg) | [Portrait](Lesson390.jpg) | [Landscape](Lesson844.jpg) |
| Cast after learning | [Desktop](Cast.jpg) | [Portrait](Cast390.jpg) | [Landscape](Cast844.jpg) |
| Check the timber rack | [Desktop](Delivery.jpg) | [Portrait](Delivery390.jpg) | [Landscape](Delivery844.jpg) |
| Read the fish count | [Desktop](Return.jpg) | [Portrait](Return390.jpg) | [Landscape](Return844.jpg) |
| Leave Signe’s letter for later | [Desktop](Dawn.jpg) | [Portrait](Dawn390.jpg) | [Landscape](Dawn844.jpg) |
| Keep camping with a fresh fish | [Desktop](Morning.jpg) | [Portrait](Morning390.jpg) | [Landscape](Morning844.jpg) |

## Timing and limits

### Fourteen-minute day

Unity 6000.3.31f1 ProofMac on `3b310e94`, with the mill replay corrected in `2d62ee00`. The journal offers [28 seconds for one grain](Clock/Grind.jpg). The player waited at the mill through a reload, collected the paid sack and returned to the hall with an ongoing partnership. The previous replay looked for a 14.4-second button and stopped before ordering in all three windows.

| Route | Desktop elapsed | Portrait elapsed | Landscape elapsed | Calendar ticks | 1× seconds |
| --- | ---: | ---: | ---: | ---: | ---: |
| `opening-mill` | 8.01 | 7.73 | 7.77 | 6,659–6,664 | 1,165.33–1,166.20 |
| `opening-knot` | 6.82 | 6.47 | 6.43 | 888 | 155.40 |
| `quiet-yard` | 3.94 | 3.70 | 3.87 | 4,611 | 806.93 |
| `quiet-camp` | 2.84 | 2.87 | 2.94 | 5,081 | 889.18 |

Elapsed seconds measure automated input and batched advances from Play. The final column includes skipped sleep at 175 ms per calendar tick. Portrait reached the mill outcome five ticks earlier than the other windows. All twelve routes finished under both half-hour limits. A new player’s reading, exploration and decisions are unmeasured.

The [portrait mill order](Clock/GrindPhone.jpg) shows the same 28-second batch. At the river, a [70-second fishing trip](Clock/Launch.jpg) has [53 seconds left](Clock/Return.jpg) after 100 ticks. Halfway through a pickup, the [original route](Clock/Pickup.jpg) has 35 seconds left and the [Rowan Pass relay](Clock/Relay.jpg) displays 18 seconds, rounding up from 17.5.

### Daylight replay

Unity 6000.3.31f1 ProofMac at `c91220c6` (mill and camp) and `6457de2b` (knot and yard) used 90 ms per tick at 1×. The elapsed columns measure automated submissions and batched advances in seconds. The last column converts all calendar ticks, including skipped sleep, to normal-speed seconds. Neither column measures a person learning the game. Both quiet routes now require a morning checkpoint with the moon down.

| Scenario | Desktop elapsed | Portrait elapsed | Landscape elapsed | Ticks | 1× seconds |
| --- | ---: | ---: | ---: | ---: | ---: |
| `opening-mill` | 8.08 | 7.73 | 7.63 | 6,419–6,424 | 577.71–578.16 |
| `opening-knot` | 6.83 | 6.30 | 6.48 | 888 | 79.92 |
| `quiet-yard` | 4.29 | 4.00 | 4.15 | 4,611 | 414.99 |
| `quiet-camp` | 2.84 | 2.84 | 2.77 | 5,081 | 457.29 |

The mill took five extra ticks in landscape. The other routes matched across sizes. Compare the delivery reminder on [desktop](Clock/Delivery1280.jpg), [portrait](Clock/Delivery390.jpg) and [landscape](Clock/Delivery844.jpg).

The day changed at 03:00. In the first village replay the sky clock still read Night. The revised run waited until the 07:00 sunrise before saving and reloading. The camp route restored at 08:20 after sleep, packing up and cutting a fir. The village route also includes bringing home the automatic catch before starting another cast. The older village total below ends earlier.

The same pace appears on the [market road](../MarketDay/ActPlan.jpg) and the [bridge comparison](Clock/Measured.jpg). The two-stone trip took 145 ticks instead of 315, displayed as 13.1 and 28.4 seconds. The skiff offered a [36-second trip](Clock/Net.jpg) and showed [27 seconds left](Clock/Fishing.jpg) after 100 ticks. The [ordinary pickup](Clock/OldHalf.jpg) and [Rowan relay](Clock/RelayHalf.jpg) showed 18 and 9 seconds remaining halfway through their respective 36 and 18 second trips.

### Earlier recordings

These Unity 6000.3.31f1 ProofMac recordings come from [#679](https://github.com/mortenbroesby/beyond-the-hills/pull/679). The [trial](../../Assets/Play/Proof/TimedOpeningProof.cs) measures elapsed seconds from Play using the player’s real-time clock. It advances the simulation in batches and submits controls automatically. The 1× column includes skipped sleep and uses the recorded clock rate of 5/6. For a replay, divide the new tick count by `20 × SimulationClock.ClockRate` from [the build under test](../../Assets/Simulation/SimulationClock.cs). Neither measurement predicts how long a new player will spend reading, deciding or finding controls.

| Scenario | Desktop elapsed | Portrait elapsed | Landscape elapsed | Ticks | Recorded 1× seconds |
| --- | ---: | ---: | ---: | ---: | ---: |
| `opening-mill` | 7.67 | 7.46 | 7.46 | 6,419 | 385.14 |
| `opening-knot` | 6.75 | 6.37 | 6.48 | 888 | 53.28 |
| `quiet-yard` | 3.73 | 3.56 | 3.63 | 3,807 | 228.42 |
| `quiet-camp` | 2.80 | 2.80 | 2.77 | 5,081 | 304.86 |

The Mac windows use automated submissions, the ordinary role tab, a simulation destination for the shelter approach and direct camera framing for inspection. The solo route skips the opening film. Each run uses the ordinary settlement draw and starting stock. No fixture grants, artificial pack filling, simulated human reactions or gameplay deadline. Hardware touch and Web were outside this run.
