- [x] 1. Check stock limits, delivery reservations and physical pickup. Exercise automated cuts, outages, recovery and invalid saves.
- [x] 2. Remove standalone production, add upgrade controls and render stocked mill racks, board stacks and a mechanical feeder.
- [x] 3. Check battery protection, real flows, time estimates, topology, save and fuel behavior.
- [x] 4. Build and verify the endgame trial using real connections and deliveries.
- [x] 5. Inspect player screens and motion, run simulation, coverage and strict validation and document limitations.
- [x] 6. Check cell costs, charge, throughput, refunds, restore and neighboring links in the demo.

## Verification

- Ran the full Release suite with `dotnet run --project Tests -c Release`, including feeder stock, pickup, outages, save rejection, mixed reserves, islanded grids and six hours of stored power.
- In a separate Electric city simulation, checked settlement checkpoint acceptance each second for 950 seconds. Stored planks rose from 13 to 127 by second 900 with normal deliveries. This measures a stocked trial, not long-term balance.
- Built ValleyBuild.ProofMac and ran electric-works and utility-yards at 390×844 and 844×390, scenarios at 390×844 and 1440×900, power-view at 390×844 and wind-power at 844×390. Checked moving mill parts, stock, matching battery links and gauges from four angles, installation, reserve control, save recovery and the village opening.
- Mac player window sizes exercise layout. Physical touch, Web and player preference for cell costs and reserve size remain unverified. No deployment.
- Dock and friends passed at 390×844. Checked the joystick at rest, drag and release before and after founding. The dock test now waits for an eligible neighbour because mill deliveries change who is at the door.
