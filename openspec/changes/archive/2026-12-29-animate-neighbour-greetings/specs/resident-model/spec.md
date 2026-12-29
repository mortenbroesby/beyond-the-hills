## ADDED Requirements

### Requirement: Visible neighbour conversations
The game SHALL show natural idle motion for resting villagers and mutual attention between neighbours sharing a cottage visit or an ordinary square stop without changing their duties or visit length.

#### Scenario: Two residents settle together
- **WHEN** both residents arrive empty handed at the same cottage gate or ordinary square
- **THEN** they face each other and continue to breathe and shift their weight independently without a repeating hand signal

#### Scenario: Interrupted or unavailable exchange
- **WHEN** one leaves, walks or works, a festival dance takes priority, or reduced motion is enabled
- **THEN** the social pose yields to the current action or a quiet stance and no reserved action delays either resident

#### Scenario: Final adjustment at the meeting place
- **WHEN** a pair is together and only tiny standing position adjustments remain
- **THEN** their feet settle as they begin resting without marching in place, and the walk animation resumes on departure

#### Scenario: An unoccupied resident waits alone
- **WHEN** an empty-handed villager rests without a companion
- **THEN** the standing pose continues to move subtly until interrupted and freezes when paused
