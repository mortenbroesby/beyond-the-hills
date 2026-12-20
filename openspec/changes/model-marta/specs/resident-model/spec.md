## ADDED Requirements

### Requirement: Playable three-dimensional Marta

Marta SHALL use one articulated solid model throughout the playable village.

#### Scenario: Direction and zoom

- **WHEN** Marta walks in any of eight directions and the player zooms
- **THEN** the same figure follows the ground heading and retains its scale in world units

#### Scenario: Work and return

- **WHEN** Marta chops a tree and carries the log back to the hall
- **THEN** her arms change from work to a two-handed carry and the solid disappears at handoff

#### Scenario: Motion preference

- **WHEN** reduced motion is enabled
- **THEN** the stride is subdued and repeated chopping movement stops without changing work timing
