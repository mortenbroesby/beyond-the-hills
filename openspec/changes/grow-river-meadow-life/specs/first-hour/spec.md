## ADDED Requirements

### Requirement: Bring a smith's lesson home

Runa SHALL be able to befriend the travelling smith and pass his technique to a resident independently of equipment orders.

#### Scenario: Two visits
- **WHEN** Runa chooses to talk to Sindre at a service point and returns on a later day
- **THEN** he remembers the meeting and offers a lesson through a second conversation
- **AND** same-day repeats, payment, remote inspection and Back cannot earn friendship or alter the lesson

#### Scenario: Teach at home
- **WHEN** Runa confirms a named idle learner at the finished hall after becoming friends
- **THEN** that resident alone learns the technique and can use it in Village view
- **AND** a changed candidate, busy worker, second attempt or remote offer has no effect

#### Scenario: A real charge
- **WHEN** an eligible apprentice and another available worker could smelt the same iron order
- **THEN** the apprentice is preferred and needs ten percent fewer base smelting ticks with unchanged ore, charcoal and output
- **AND** prior or missing study, supply runs, kilns and collection cannot receive a second reward

#### Scenario: Restore the lesson
- **WHEN** returning to the same build after meeting, teaching or starting the charge
- **THEN** the same friend, learner, order and remaining work persist
- **AND** impossible dates, an unearned lesson, multiple apprentices or a hero as learner are rejected

### Requirement: Mark Rowan Pass for merchants

After surveying the watchtower Runa SHALL be able to open a pass by travelling to its far end and explicitly paying one personal log.

#### Scenario: A choice in the hills
- **WHEN** Runa follows the tower clue, surveys and walks the upper trail
- **THEN** the route remains closed until she confirms the shown cost at the far end
- **AND** leaving, arriving without timber, inspecting remotely and a second confirmation spend nothing
- **AND** an opened route survives role changes, founding and same-build recovery while an unsurveyed opening fails validation

#### Scenario: Compare two dispatches
- **WHEN** a qualified village calls the same regional merchant with and without a marked path connected through the watchtower to its hall
- **THEN** the offers and countdown show the connected relay taking 12 seconds at 1× and the usual road taking 24
- **AND** an existing journey keeps its selected route through opening, loss of access and recovery
- **AND** the same cancellation, once-daily receipt, supper, storage and project checks still apply

#### Scenario: Arrive without reopening the journal
- **WHEN** Runa stops at the far end after the survey
- **THEN** the nearby discovery action opens the pass choice and remains available to revisit after marking
- **AND** arrival, inspection and leaving keep the pack unchanged

### Requirement: Return to Rowan Pass together

The marked pass SHALL offer a voluntary return walk from the hall with an available neighbour and a hammer.

#### Scenario: An invitation with a cost in time
- **WHEN** Runa equips a hammer at the hall and confirms a named free neighbour on a connected route with sufficient daylight
- **THEN** both travel on foot and the neighbour is unavailable for another job
- **AND** a missing hammer, stale invitation, blocked route or second invitation sends nobody else and charges nothing

#### Scenario: Interrupted walk
- **WHEN** the player changes roles and restores the same build on the way
- **THEN** the same neighbour continues with the remaining wait and cannot be duplicated by a malformed save
- **AND** cancellation, lost access or timeout sends the neighbour home without signing or moving Runa on their behalf

#### Scenario: Two names on the marker
- **WHEN** Runa and her neighbour reach their separate places at the pass
- **THEN** only an explicit confirmation with the hammer equipped signs both names and starts the return to the hall
- **AND** the same tool remains equipped, the credit persists through recovery and no second signing or trade bonus is possible

#### Scenario: Prepare in the village
- **WHEN** a player uses the inn, skiff freight and hall crafting on a return journey
- **THEN** a packaged replay demonstrates the lodging, cargo transfer, actual tool payment and accompanied walk through handoff and recovery
- **AND** solo visits remain possible without these preparations

#### Scenario: Runa arrives ahead of her companion
- **WHEN** Runa waits at the pass for longer than the ordinary idle delay during a return walk
- **THEN** waiting on the map advances the guest without assigning Runa automatic work in either role
- **AND** cancellation or expiry restores ordinary eligibility for idle help
