## ADDED Requirements

### Requirement: Monster-specific responses
Combat SHALL reward reading distinct visual and audible warnings.
#### Scenario: Heavy armour
- **WHEN** a troll or warden is outside recovery
- **THEN** thrust cannot damage it or spend stamina, and after impact the warden offers a shorter opening than a troll
#### Scenario: Venom
- **WHEN** a living spider lands unblocked venom
- **THEN** the marked patch continues hurting a stationary hero during recovery, while leaving it or guarding the initial hit avoids lingering damage
#### Scenario: Warning
- **WHEN** a monster starts an attack with Nature enabled
- **THEN** its call distinguishes troll, spider, warden club or quake and muted play retains the visual warning

### Requirement: Return to base
Defeat SHALL return Runa to the founding hall on every difficulty.
#### Scenario: Either entrance
- **WHEN** health reaches zero
- **THEN** the hero appears at the hall with coins and pack intact, preserving the existing vault wager and cleared encounters
