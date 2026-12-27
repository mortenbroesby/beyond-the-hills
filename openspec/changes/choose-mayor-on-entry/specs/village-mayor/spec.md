## ADDED Requirements
### Requirement: In-world planning choice
The player SHALL choose between personal construction and appointing a mayor over the visible village with neither option preselected.
#### Scenario: Enter a village
- **WHEN** a player starts with a village or enters Established village
- **THEN** the world appears before the choice and planning and play wait for an explicit answer
#### Scenario: Found as Runa
- **WHEN** Runa confirms a hall site and calls the cart
- **THEN** the question waits until the settlers arrive and either answer keeps Runa under player control
#### Scenario: Choose responsibility
- **WHEN** the player chooses I’ll build or Appoint mayor
- **THEN** the first leaves new building orders to the player and the second delegates them, both reversible through Mayor
#### Scenario: Resume
- **WHEN** a same-build checkpoint is restored
- **THEN** only an unanswered choice reopens and an answered one retains current planning responsibility
