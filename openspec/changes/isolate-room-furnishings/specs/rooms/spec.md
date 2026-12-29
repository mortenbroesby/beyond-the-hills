## ADDED Requirements

### Requirement: Stable room contents across construction and recovery

Room initialization and recovery SHALL preserve stable storage order and valid room geometry independently of worker dispatch.

#### Scenario: Revisit default furnishings
- **WHEN** a completed building receives its initial furnishings twice
- **THEN** the same chest identities, inventories, order and floor positions remain on every level

#### Scenario: Inspect saved storage
- **WHEN** checking rooms before restoring a settlement
- **THEN** every chest or store anchor has exactly one valid inventory and padding remains empty
- **AND** existing permanent hall stores, outdoor bins and reachable floor rules still apply
