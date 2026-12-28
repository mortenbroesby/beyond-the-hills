## REMOVED Requirements

### Requirement: Wolf spider silhouette

**Reason**: The owner has retired underground enemies and hazards.
**Migration**: Replace encounter checks with the safe exploration scenarios. No cross-build save migration.

## ADDED Requirements

### Requirement: Safe working mine

The mine SHALL offer direct exploration without combat, hazards or defeat.

#### Scenario: Visit and return

- **WHEN** Runa enters from the arch, explores the galleries and returns
- **THEN** she encounters worked rock, timber supports and visible seams without enemies, combat controls, fighting music, damage or forced retreat
- **AND** she can always leave with her pack and collection intact

#### Scenario: Steering and mining

- **WHEN** Runa approaches a seam, equips a pickaxe and explicitly mines
- **THEN** completion grants ore or a gemstone and marks the seam worked
- **AND** tapping empty floor, cancelling or leaving does not grant items

### Requirement: Lasting gemstone journal

Runa SHALL be able to discover a complete set, sell any owned stone and retain the discovery.

#### Scenario: Sell the last stone

- **WHEN** Runa sells her only specimen of a variety at the trading post
- **THEN** her holding drops to zero, coins increase once, the journal retains the discovery and another sale is unavailable

#### Scenario: Complete and recover

- **WHEN** Runa finds the final variety and restores a same-build checkpoint
- **THEN** the illustrated journal still shows the completed set, accurate holdings and worked seams
- **AND** invalid inventories and foreign checkpoints are rejected
