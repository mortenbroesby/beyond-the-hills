## ADDED Requirements

### Requirement: Woodcutters collect their own timber

A woodcutter SHALL visibly collect and stow the single log associated with a successful cut.

#### Scenario: Final stroke and collection
- **WHEN** a working cutter finishes felling a mature tree in view
- **THEN** the axe finishes at the trunk and the tree tips away from the cutter
- **AND** the cutter stoops and grips one low log before raising it for the return

#### Scenario: Delivery to a lodge
- **WHEN** the worker reaches the woodcutter with the log
- **THEN** the hands guide it to the rack before release and only the deposited stock remains
- **AND** the next pickup and the seed award keep their original timing

#### Scenario: Interruption
- **WHEN** the player pauses, interrupts work, restores a game or requests reduced motion
- **THEN** paused contact holds and no obsolete motion, phantom stock or duplicate carried log survives a change of state

#### Scenario: Accelerated return
- **WHEN** a player fast-forwards during a cut or the return trip
- **THEN** the cutter keeps up with the current trip and the next stock event clears the load
- **AND** ordinary presentation such as camera and water speed is unaffected

#### Scenario: Room to swing
- **WHEN** a woodcutter is working at a mature spruce
- **THEN** the low branches clear the axe and the cut length comes from the lower trunk
- **AND** untouched trees retain their shapes and a cancelled job leaves no lingering work pose
