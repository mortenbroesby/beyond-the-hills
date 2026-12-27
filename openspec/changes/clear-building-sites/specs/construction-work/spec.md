## ADDED Requirements

### Requirement: Clear before delivery
Confirmed player construction on vegetation SHALL reserve the selected yard and clear it before delivering building supplies.

#### Scenario: Preview and cancel
- **WHEN** a player moves, rotates or abandons a preview over unclaimed trees or shrubs
- **THEN** the plants, stores and work orders remain unchanged and a protected plot still blocks confirmation

#### Scenario: Work in order
- **WHEN** the player confirms a building on eligible vegetation
- **THEN** a faint outline and the remaining plants occupy the yard while a worker clears it before the first delivery, leaving outside plants unaffected

#### Scenario: Interrupted work
- **WHEN** the player pauses or restores midway through clearing
- **THEN** the remaining plants and clearing time persist and the worker cannot earn the same log twice

#### Scenario: Clear ground
- **WHEN** an ordinary order has no clearing work
- **THEN** normal construction timing and delivery apply immediately
