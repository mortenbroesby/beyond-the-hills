## Painted merchant
- [x] 3.1 Replace the riddle trial with direct shopping in three painted drawers per page.
- [x] 3.2 Test discovery gates, coin payments, planting, recovery and repeat purchases.
- [ ] 3.3 Verify the cave journey, controls, exits, ordinary title and Web preview.
- [x] 3.4 Verify first prices, cheaper refills and separate purses.
- [x] 3.5 Test rotating post demand, receipts, save and reset across stores and ores.

## Verification

- `dotnet run --project Tests -c Release -- --gem-mine` passed. Tests cover six purchased varieties, prior gem sales, insufficient funds, full seed stores, repeat purchases, checkpoint validation and actual crop progress after planting at home.
- `ValleyBuild.ProofMac` with `-valleyScenario red-door` passed on 390×844, 844×390 and 1280×720. The player mines quartz, visits the counter, inspects locked stock, changes pages, cancels and pays, checks a receipt, restocks, runs out of coins, leaves, revisits and returns home. Full-screen review confirmed the stick remains outside. The preview and physical touch checks are separate.
- The same focused suite passed the four-sale limit, premium exhaustion, independent buying, restored allowance, invalid counters, next-day rotation and buyback bounds on all nine goods.
- Mac red-door checks at 390×844, 844×390 and 1280×720 also exercised the bread premium, base price, last sale through Ores, receipt, purchase after closing and exit. Reviewed Demand, Filled and Closed across those sizes. The separate 1600×450 shop and 390×844 satin-menu checks passed before the trading-post addition.
