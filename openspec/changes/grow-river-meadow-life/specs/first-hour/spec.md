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
