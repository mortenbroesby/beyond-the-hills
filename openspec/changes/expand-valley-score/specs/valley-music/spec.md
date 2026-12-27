## ADDED Requirements

### Requirement: Extended village rotation
The village SHALL shuffle six original scores with overlapping transitions.
#### Scenario: An uninterrupted round
- **WHEN** a player listens across two rounds
- **THEN** each round plays all six pieces once with no immediate repeat between rounds
- **AND** both voices are audible during each 2.5-second transition
#### Scenario: Special music
- **WHEN** a player mutes music or enters a cave
- **THEN** the existing mute and expedition controls continue to apply independently of nature

#### Scenario: Retire the rejected recording
- **WHEN** a round plays
- **THEN** the four originals, Snowmelt and Across the Footbridge play and Cloudberry Hill is absent

### Requirement: Footbridge theme
Across the Footbridge SHALL keep its walking rhythm and give the soloists a shared tune.
#### Scenario: Soloist handoff
- **WHEN** the whistle enters and the piano returns
- **THEN** both restate the opening melody above the plucked accompaniment

### Requirement: Snowmelt phrasing
Snowmelt SHALL use a recurring piano question with a changing answer.
#### Scenario: Listening to the final return
- **WHEN** the closing section begins
- **THEN** the opening question returns above the quiet accompaniment and resolves lower than before
