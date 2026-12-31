## ADDED Requirements

### Requirement: Player authority over Runa
The game SHALL choose idle assistance for Runa only while the player is away in Village.

#### Scenario: Wait while playing
- **WHEN** Runa is selected and the player waits through several idle delays, reads a journal or restores a save
- **THEN** she remains available for direct input without starting a cast or cut and no Take over action appears
- **AND** a player-requested job or repeating order still works

#### Scenario: Return before the job pays
- **WHEN** the player selects Runa during the automatic walk to the bank or a cut
- **THEN** control returns immediately without a reward, spent tree or lingering reeling attempt
- **AND** she can move or start a personal job without another takeover step

#### Scenario: Join a line in the water
- **WHEN** the player selects Runa after the line is in the water
- **THEN** the current cast is under player control with Reel and Stop immediately available and no Take over prompt
- **AND** switching views and restoring preserve the spent attempt and stopping leaves Runa waiting for the player

#### Scenario: Carry a load back
- **WHEN** the player returns after Runa earns a fish or log
- **THEN** the load reaches its destination once and Runa remains under player control after delivery

#### Scenario: Leave her in Village
- **WHEN** the player switches to Village with Runa free during daylight
- **THEN** she can help after the normal delay and resume that work on a Village reload
- **AND** changing control does not change the mayor's authority

#### Scenario: An empty-handed player at the rack
- **WHEN** a selected Runa finishes the automatic log delivery she was already carrying
- **THEN** the rack receives its log and she waits at the gate without walking back to the hall or taking another job

#### Scenario: Inspect the catch on a phone
- **WHEN** the player puts off Signe’s letter during the delivery
- **THEN** the carried fish and delivery status are visible together and Runa keeps the catch
