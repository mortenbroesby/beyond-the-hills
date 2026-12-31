# The same market day, twice

Marta brings in a sheaf even if Runa stays out of the way. At 18:00 Birk walks to the square with Marta if you watched and with Knud if you welcomed him. What changes most by nightfall is who is home. Welcoming Knud puts a ninth place at supper and changes whose turn it is to stay up.

| Moment | Take part | Watch |
|---|---|---|
| 06:20 · On the ripe plot | ![Marta at work](ActHarvest.jpg) | ![Same harvest](WatchHarvest.jpg) |
| 06:30 · Leaving for the farm | ![Sheaf in hand](ActSheaf.jpg) | ![Same delivery](WatchSheaf.jpg) |
| 08:20 · Willows | [Repair the landing](ActLanding.jpg) | [Leave the damage](WatchLanding.jpg) |
| 08:40 · Farm gate | [Road laid](ActRoad.jpg) | [Bare ground](WatchRoad.jpg) |
| 12:10 · Cottage | [Knud arrives](ActHome.jpg) | [Vacancy](WatchHome.jpg) |
| 17:20 · Together | ![Evening by the fire](ActFire.jpg) | ![The same gathering](WatchFire.jpg) |
| 02:10 · Quiet hours | [Seven asleep](ActNight.jpg) | [Six asleep](WatchNight.jpg) |
| After night reload | [Suppers, first page](ActDiners.jpg) | [Suppers, first page](WatchDiners.jpg) |

## Eight people to follow

Times follow the ten-minute clock displayed in play. The links go to the selected resident at the same clock time in each run. All eight kept their homes and ate fish. The simulation also checked their identities and homes at night, including the sleeping residents who are hidden in the wide view.

| Resident | Activity | Take part | Watch | At 02:10, active / unattended |
|---|---|---|---|---|
| Marta | Harvesting | [06:20](ActMarta.jpg) | [06:20](WatchMarta.jpg) | Asleep / asleep |
| Erik | Visiting | [15:00](ActErik.jpg) | [15:00](WatchErik.jpg) | Asleep / asleep |
| Gunnar | Visiting | [11:40](ActGunnar.jpg) | [11:40](WatchGunnar.jpg) | Asleep / asleep |
| Viggo | Visiting | [11:40](ActViggo.jpg) | [11:40](WatchViggo.jpg) | Asleep / asleep |
| Olav | Bonfire | [17:20](ActOlav.jpg) | [17:20](WatchOlav.jpg) | Asleep / asleep |
| Hedda | Bonfire | [17:20](ActHedda.jpg) | [17:20](WatchHedda.jpg) | Asleep / on duty |
| Elin | At the Lantern Inn | [20:00](ActElin.jpg) | [20:00](WatchElin.jpg) | On duty / on duty |
| Birk | Walk to the square with Knud / Marta | [18:00](ActBirk.jpg) | [18:00](WatchBirk.jpg) | On duty / asleep |

## Where the choices matter

1. Watch Marta leave the hall. Her first replay showed a harvest in the work record while she stood trapped by neighbours. The regression checks her feet at the plot, the departing sheaf, stationary neighbours and the one grain and one seed gained by 08:00.
2. Take control of Runa. Walk to Willows from the harbour page and spend one pack log on repairs. Bend stays damaged. Use the journal to find Yrsa, walk to the cart and [spend the remaining log for two boards](ActTrade.jpg). A second purchase fails. Village timber and boards are untouched.
3. Switch back to village work and [preview the four steps](ActPlan.jpg) from the farm gate towards the hall. Confirm to lay five cells. The track marks the route. The updated preview shows 3.2 seconds at 1× for this path. The earlier 5/6 build showed 2.2 seconds. Laying the track changes neither walking speed nor distance.
4. Review the waiting visitor at the hall. Invite Knud at 11:40. He walks to [his own cottage](ActKnud.jpg), eats with the others and sleeps at home. In the unattended run he waits, Runa keeps both logs and there is no sale, road or repair. The two night duties rotate by day and position in the active roster, so the ninth adult moves one duty from Hedda to Birk.

## Repeat the comparison

Run `dotnet run -c Release --project Tests -- --market-day` and Unity 6000.3.31f1 ProofMac scenario `market-day`. The latter uses Play → River Meadow → Normal → Start with a village with hints off, then loads a prepared day for a controlled comparison. For unprepared starts see [the first half hour](../FirstHalfHour/README.md).

The fixture uses seed 9, planning off, 12 planks and 20 bread, a farm and a cottage, a walk to survey both shores, a household welcomed on day two and bread reset to 20. At 06:00 on spring day three, acknowledge the letter, add a second pack log and ripen one legal wheat square. Save once. Reload those bytes for each run. From then on the player advances ordinary simulation ticks. The unattended run only observes until the night report. Both runs save and resume at 02:10 and check every resident’s identity, home, job and meal, the guest, Runa’s pack, road, repair and market state.

| Mac window | Harvest load | Evening | Quiet hours | Active decisions |
|---|---|---|---|---|
| 390×844 | [Act](ActSheaf390.jpg) / [Watch](WatchSheaf390.jpg) | [Act](ActFire390.jpg) / [Watch](WatchFire390.jpg) | [Act](ActNight390.jpg) / [Watch](WatchNight390.jpg) | [Trade](ActTrade390.jpg), [road](ActPlan390.jpg), [Knud](ActKnud390.jpg) |
| 844×390 | [Act](ActSheaf844.jpg) / [Watch](WatchSheaf844.jpg) | [Act](ActFire844.jpg) / [Watch](WatchFire844.jpg) | [Act](ActNight844.jpg) / [Watch](WatchNight844.jpg) | [Trade](ActTrade844.jpg), [road](ActPlan844.jpg), [Knud](ActKnud844.jpg) |

Desktop views use 1280×720. The runs use automated controls, camera framing and batched time. Phone proportions here are Mac windows. Physical touch and Web remain separate checks.
