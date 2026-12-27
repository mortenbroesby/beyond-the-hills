## ADDED Requirements

### Requirement: Exact archive moves
The coverage check SHALL allow unchanged active metadata to move to a new dated archive for the same change without counting the move as implementation evidence.

#### Scenario: Accepted records only
- **WHEN** one or more active changes move to dated archive directories with identical metadata and only Markdown changes accompany them
- **THEN** the cumulative coverage check passes without a new active task

#### Scenario: Unproven move
- **WHEN** archived metadata is copied, modified, assigned to another change, added under an invalid date or replaces existing metadata
- **THEN** the archive exception does not apply

#### Scenario: Unrelated implementation
- **WHEN** an archive also changes implementation without a qualifying active change
- **THEN** the coverage check fails even when archived tasks contain completed checkboxes
