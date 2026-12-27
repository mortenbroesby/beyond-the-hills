## ADDED Requirements
### Requirement: Optional reeling on automatic casts
The player SHALL be able to reel in Runa view during an automatic shore cast without taking over her job.
#### Scenario: Join
- **WHEN** Runa reaches the bank while helping the village or repeating Fish
- **THEN** the player guiding Runa sees the timing band and can shorten the cast once per pass without cancelling work
#### Scenario: Change views
- **WHEN** the player watches village help from Village view and returns to Runa
- **THEN** no reel action is available in Village and the same cast continues on return without a fresh attempt
#### Scenario: Finish or cancel
- **WHEN** a pull succeeds, misses or is ignored
- **THEN** normal completion awards one catch and skill update and delivery continues, while interruption before completion clears the attempt without a reward
#### Scenario: Resume
- **WHEN** an attempted pass is saved and restored
- **THEN** the attempt remains spent and the clock resumes with its saved progress
