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
