## ADDED Requirements

### Requirement: Delegated expansion
An appointed steward SHALL grow a resident’s village on Easy, Normal and Hard without requiring a tutorial, hall click or other player action.

#### Scenario: An unattended camp
- **WHEN** a resident starts a Normal or Hard valley with an active steward
- **THEN** a worker starts the hall within five seconds and consumes a real plank
- **AND** work progresses to timber, food production and housing over subsequent days

#### Scenario: A prepared village
- **WHEN** an Easy resident leaves the village to the steward
- **THEN** the village adds workshops and homes using its starting hall

#### Scenario: Player authority
- **WHEN** the player takes over planning
- **THEN** no new automatic orders appear until stewardship resumes
- **AND** existing projects retain their material and work progress
