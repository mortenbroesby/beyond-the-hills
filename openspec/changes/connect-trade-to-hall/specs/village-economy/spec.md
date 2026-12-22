## ADDED Requirements

### Requirement: Weigh a regional pickup against a civic stage
Village SHALL show how the next hall stage would fare after a merchant exchange without ordering it or spending goods during review.

#### Scenario: Surplus funds the last stone
- **WHEN** a player has spare timber beyond the footings and needs one stone
- **THEN** the board points to offers and the correct direction covers materials only after settlement, with a separate action to lay footings

#### Scenario: The other good becomes scarce
- **WHEN** the proposed export would leave a shortfall after other construction commitments
- **THEN** show the outstanding planks and stone for the current stage including any newly created deficit

#### Scenario: Interrupted trade
- **WHEN** the player cancels, restores or loses needed stock while waiting
- **THEN** keep existing pickup protections and recompute the projected balance without double credit

#### Scenario: Non-material requirements
- **WHEN** materials suffice but study, food, season or biscuits prevent construction
- **THEN** retain the blocker and never promise construction readiness or allow a personal trade to commit the village
