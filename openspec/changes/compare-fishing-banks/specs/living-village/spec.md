## ADDED Requirements

### Requirement: Compare fishing routes

A Village player SHALL be able to judge a fishing site by the trip required to deliver food.

#### Scenario: Preview a bank
- **WHEN** a player moves or rotates a legal fisher hut plan
- **THEN** show the river or sea bank selected by dispatch and estimated return trip walking time from the hall including the proposed walls
- **AND** distinguish the cast from walking and explain the one-fish return

#### Scenario: Avoid false promises
- **WHEN** the yard is invalid, unexplored or the walk is blocked
- **THEN** avoid a stale or negative estimate and leave placement rules intact

#### Scenario: Try both routes
- **WHEN** starting either temporary trial
- **THEN** present a selected site without ordering it and allow an explicit build
- **AND** compare actual supper deliveries including same-build recovery without replacing ordinary progress or changing Runa's cast

#### Scenario: Compare two sites without ordering
- **WHEN** a Village player pins a valid fisher hut plan and moves to another site
- **THEN** show the pinned walk for comparison and allow returning to that location and rotation without spending
- **AND** clear the comparison on leaving placement and check validity again before displaying an estimate
