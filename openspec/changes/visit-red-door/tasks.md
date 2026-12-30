## Painted merchant
- [x] 3.1 Replace the riddle trial with direct shopping in three painted drawers per page.
- [x] 3.2 Test discovery gates, coin payments, planting, recovery and repeat purchases.
- [x] 3.3 Verify the cave journey, controls, exits, ordinary title and Web preview.
- [x] 3.4 Verify first prices, cheaper refills and separate purses.
- [x] 3.5 Test rotating post demand, receipts, save and reset across stores and ores.

## Mosgrim
- [x] 4.1 Verify physical approach, discovery, remote refusal, preview and save behaviour.
- [x] 4.2 Build the round entrance, contextual prompt and approved underground painting.
- [x] 4.3 Exercise the packaged journey and inspect the whole screen on phone and desktop.
- [x] 4.4 Check arrival framing, inherited map views and return after the header obscured the door.
- [x] 4.5 Reproduce keyboard entry with held movement and check the same-frame position and purchase.
- [x] 4.6 Fit the stonework and verify the exterior at six depths, on desktop and both phone layouts.
- [x] 4.7 Compare the darker crystal-lit door with the previous entrance, including reduced motion.
- [x] 4.8 Remove the exterior lamp and support, preserving ambient light, indoor light and other mine fixtures.
- [x] 4.9 Deepen the threshold shadow and check matched views at six depths in three layouts.
## Verification

- `dotnet run --project Tests -c Release -- --gem-mine` passed. Tests cover six purchased varieties, prior gem sales, insufficient funds, full seed stores, repeat purchases, checkpoint validation and actual crop progress after planting at home.
- `ValleyBuild.ProofMac` with `-valleyScenario red-door` passed on 390×844, 844×390 and 1280×720. The player mines quartz, visits the counter, inspects locked stock, changes pages, cancels and pays, checks a receipt, restocks, runs out of coins, leaves, revisits and returns home. Full-screen review confirmed the stick remains outside. The preview and physical touch checks are separate.
- The same focused suite passed the four-sale limit, premium exhaustion, independent buying, restored allowance, invalid counters, next-day rotation and buyback bounds on all nine goods.
- Mac red-door checks at 390×844, 844×390 and 1280×720 also exercised the bread premium, base price, last sale through Ores, receipt, purchase after closing and exit. Reviewed Demand, Filled and Closed across those sizes. The separate 1600×450 shop and 390×844 satin-menu checks passed before the trading-post addition.
- After integrating on-demand artwork, red-door passed again at all three Mac sizes and asset-demand passed at desktop size. Web preview 1a84891e used ValleyBuild.Web, the bundled cache worker and Tools/package-web.sh. Chrome via the temporary public URL passed 390×844 emulated touch and 1280×720 mouse for inspection, cancel, purchase (12 → 9), refill price, second page and exit. The ordinary URL showed the title. This Web preview predates the daily post change. Physical touch and long-term balance remain unverified.
- Mosgrim pass. The focused gem-mine simulation verifies reachability for 64 seeds × six galleries, rejection away from the door, discovery, checkpoint restore and repeat purchases. ProofMac red-door passed at 390×844, 844×390 and 1280×720. The journey steers from the rails with an outdoor turn of 135°, checks for remote and paused access, opens the counter, cancels and buys, returns to the threshold and leaves for home. The stick stays at the lower left through approach and release and disappears inside. Inspected Cave, Threshold, Visit and Outside framing. ProofMac gem-mine passed at 1280×720. Physical phone and outdoor door are outside this run.
- The Mac proof supplies the F action and held backward input together at the edge, advances 0.2 seconds and asserts zero steering, unchanged coordinates and clock, open counter and enabled refill. Passed at all three sizes. The full desktop gem-mine journey passed again.
- Entrance lighting. ValleyBuild.ProofMac red-door passed at 390×844, 844×390 and 1280×720. Compared Cave, Threshold and Outside against the previous entrance. Checked Stone0 through Stone5 with reduced motion and confirmed a continuous floor and arch, no post or lantern at the door, and shop access clear of ore targets. ProofMac gem-mine passed at 1280×720. Chrome loaded all 36 comparison images. WebGL gameplay and physical phones were not retested for this pass.
- Threshold shade. ProofMac red-door passed at 390×844, 844×390 and 1280×720 including all six depths. Desktop gem-mine passed. Compared with #604 at the same camera positions. At the doorstep and across the six reduced-motion views, mean RGB intensity fell 9–10% among pixels whose channel sum changed by at least six. Chrome verified all 54 comparison images. No WebGL or physical phone rerun.

## Development access
- [x] Allow the first visit without mining and check browsing, exit and unchanged purchase gates.

Decisions 26 and 27. The Release --gem-mine test failed on the old entry gate, then passed including discovery-gated purchases. Packaged Mac red-door passed at 390×844, 844×390 and 1280×720. The journey opened a zero-discovery shop, inspected Ember turnips, left with the same coins, mined quartz and bought the seeds. Stone0 showed 0/6 and an enabled Open red door. Also passed ember-turnips at 1280×720. No WebGL or physical phone gameplay run. Revisit access before release.
