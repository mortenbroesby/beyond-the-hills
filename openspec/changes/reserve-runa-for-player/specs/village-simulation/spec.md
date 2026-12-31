## ADDED Requirements

### Requirement: Player owns idle time
Runa SHALL start idle assistance only when the player is in Village control.

#### Scenario: The player stands still
- **WHEN** the player waits in direct control beyond the help delay, including after reload
- **THEN** Runa waits without accumulating help time, starting a cast or walking to a tree

#### Scenario: Hand control back
- **WHEN** Village control resumes
- **THEN** eligible idle assistance starts after the normal delay
- **AND** following a cast already underway permits reeling but never grants permission for the next job
