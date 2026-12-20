## Trial
- [x] 1. Test gate, floor, removal and unchanged housing.
- [x] 2. Connect walking, entry, floor and exit to resident play.
- [x] 3. Check simulation and OpenSpec.
- [ ] 4. Verify player recovery and portrait play before acceptance.

The Release simulation suite passed 33 groups with .NET 8.0.428, including the gate, room and layout round trip. Strict OpenSpec validation passed 27 items and the cumulative coverage check passed. See the implementation PR for Mac proof results. A human phone trial and owner review of the floor plan remain open.

## Replace the floor plan

- [ ] 5. Integrate optional tutorials, projected cottage selection and chest precedence. Test walking to any free square without crossing furniture.
- [ ] 6. Replace the floor-plan panel with the selected room treatment, walking resident, placement and safe exit.
- [ ] 7. Check portrait and landscape captures, actual projected picks, village time, role controls, same-build restore, foreign-build rejection and CI. Record outstanding human review separately.
