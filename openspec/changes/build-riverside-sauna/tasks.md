## Playable sauna
- [x] 0. Keep bank decorations and fishing trips clear of the deck, preserving ongoing casts.
- [x] 1. Register production and independent sauna unlock, siting, lifecycle and recovery checks.
- [x] 2. Route leisure guests and test arrival, closure and recovery.
- [x] 3. Integrate barrel, timber, light, steam and real seated guests.
- [x] 4. Expose build and inspection controls with placement guidance.
- [x] 5. Exercise the real venue in Mac desktop and phone framing and run validation.

The initial production Mac player passed barrel-sauna at 1280×800 and 390×844, including the independent 40-point unlock, placement, construction, checkpoint recovery, two seated villagers, eight views, reduced motion and suspension. Follow-up verification covers shoreline clutter and default social time.

Both packaged Mac runs passed again on f3b4b072 with a clean deck and the default hour of social time. Inspect [the plan](../../../captures/BarrelSauna/LiveUnlock.jpg), [the suggested bank](../../../captures/BarrelSauna/LiveShore.jpg), [the guests](../../../captures/BarrelSauna/LiveGuests.jpg), [the occupied deck](../../../captures/BarrelSauna/LiveBarrel270.jpg) and [the suspended deck](../../../captures/BarrelSauna/LiveClosed.jpg). The player uses Mac Proof and `-valleyScenario barrel-sauna`. The fixture supplies points and spare materials, then uses Build, real construction, save/restore and scheduled visits. Steam, lighting, seated contacts, suspension and reduced motion are asserted in the player.

Release simulation, replay and coverage passed in CI. Local Release simulation passed before the final bank clutter and casting checks. Production and research catalogue checks passed. Hardware phone, browser visuals and human acceptance remain open.
