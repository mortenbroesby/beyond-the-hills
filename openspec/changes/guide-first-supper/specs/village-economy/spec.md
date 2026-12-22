## ADDED Requirements

### Requirement: Reach food help from a shortage
The village SHALL be able to inspect personal and building responses to an uncovered meal without automatically assigning work.

#### Scenario: An empty camp
- **WHEN** a player opens food help from the Hard opening or an empty bread chain
- **THEN** show the camp action before a bakery and explain fishing, without spending or cancelling a trip
#### Scenario: An interrupted supply chain
- **WHEN** supplies, active commitments or existing workshops change
- **THEN** direct the player to a relevant existing site or an unconfirmed plan for the missing link
#### Scenario: Resident help
- **WHEN** the player explicitly switches to available Runa from the shortage
- **THEN** keep the cast under player control and only count fish delivered home
