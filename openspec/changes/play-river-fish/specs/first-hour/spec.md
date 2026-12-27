## ADDED Requirements

### Requirement: River tracking challenge
A personal long cast SHALL show the expected fish and offer a large skill challenge independent of ordinary fishing.

#### Scenario: Choosing the cast
- **WHEN** a player prepares a long cast
- **THEN** the preview follows cast timing, fly and environment and the fight identifies the hooked fish

#### Scenario: Playing a fish
- **WHEN** the player holds and releases the lift control
- **THEN** the zone rises and falls with inertia, progress grows in contact and falls outside, and distinct species move differently
- **AND** portrait, short landscape and desktop show the catch meter and a way to leave without moving Runa

#### Scenario: Resolving a cast
- **WHEN** progress fills, empties, time expires or the player stops
- **THEN** only success delivers one catch, skill and record through the normal route
- **AND** a valid saved fight resumes, invalid line data is rejected and automatic fishing remains independent
