## Forager trial

- [x] 1. Test assignment, visits, growth, delivery, interruption, recovery and meals.
- [x] 2. Integrate the hut, scheduling and food economy.
- [ ] 3. Expose the small model, bushes, roles and supper on phone and desktop.
- [ ] 4. Verify OpenSpec, simulation and player checks and record limits.
- [x] 5. Exercise shared garden and farm rotation, personal override and seed conservation.
- [x] 6. Check hut storage, Post collection, fallback and exactly one supper credit.

`dotnet run --project Tests -c Release` exercises real walks on two beds, garden interruption, grain and seed custody, exclusive staffing, named replacement, recovery, removal, meals and the handoff with and without a Post. On day three the hauler sleeps through a late pickup and collects after dawn. `python3 Tools/production.py --check` and all four catalog tests passed.
- [ ] 7. Check empty counter and pending pickup in both player orientations.
