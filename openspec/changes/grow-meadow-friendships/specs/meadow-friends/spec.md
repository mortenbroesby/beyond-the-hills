## ADDED Requirements

### Requirement: People have individual routines
The founded Meadow village SHALL distinguish adult interests and preferred hours and use them when arranging visits.

#### Scenario: An outing for two
- **WHEN** Runa explicitly suggests a walk to two available adults and a suitable place is reachable before supper
- **THEN** both residents walk to the same gate, keep their names and return using normal routes
- **AND** opening the preview or proposing an infeasible walk spends no time or supplies

#### Scenario: A growing village
- **WHEN** enough unassigned neighbours are free at a preferred hour
- **THEN** two may visit together without consuming the two-worker reserve, taking a delivery or disturbing Runa

### Requirement: Friendships follow actual time together
Shared memories SHALL belong to actual residents, independent of list order.

#### Scenario: A first meeting
- **WHEN** two adults spend an uninterrupted break together at a gate or wait together at the hall after supper
- **THEN** both remember the same person, day and place, with at most one gain per pair that day
- **AND** standing at the hall leaves them free for jobs

#### Scenario: Interrupted or repeated
- **WHEN** a visit is interrupted before meeting, or someone departs and another person joins
- **THEN** no unearned memory or inherited friendship appears

#### Scenario: Resume the same valley
- **WHEN** the player saves during a visit or after becoming friends and reloads in the same build
- **THEN** progress continues once and invalid or dangling relationships are rejected

### Requirement: Runa can get to know the village
The player SHALL be able to inspect personalities and relationships, follow residents and choose to speak in person.

#### Scenario: A personal visit
- **WHEN** Runa reads the village letter, finds a neighbour and speaks to them in reach
- **THEN** a reply recognises their interests, shared history or friends, and another greeting that day gives no extra progress
- **AND** reading or following alone never grants friendship

#### Scenario: Ordinary play
- **WHEN** starting an ordinary village or travelling before founding
- **THEN** the new routines and village letter remain absent

#### Scenario: Watch the conversation
- **WHEN** the player follows a pair to a gate
- **THEN** the inspector names the companion and leaves the pair visible in portrait and landscape
- **AND** the two resting neighbours turn towards one another when their feet are apart
