## Worker lifecycle
- [ ] 1. Capture the base replay and characterize pickup, handoff, rejection, interruption and recovery.
- [ ] 2. Compare Stateless and direct C# transitions and record a dependency decision.
- [ ] 3. Isolate the chosen food delivery lifecycle, preserving the existing worker state and game rules.

## Generated tests
- [ ] 4. Add locked FsCheck properties for generated operations, custody, recovery and inventory. Demonstrate failure reduction and replay.
- [ ] 5. Exercise the generated checks in CI, compare the complete settlement replay and run the existing suite.

## Future work outside this implementation
- [ ] 6. Trial catalog editing and validation in Unity.
- [ ] 7. Separate decisions from task execution and compare Unity Behavior.
- [ ] 8. Profile larger villages and assess Jobs, Burst and ECS.
