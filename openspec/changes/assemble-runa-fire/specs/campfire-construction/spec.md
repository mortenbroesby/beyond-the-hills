## ADDED Requirements

### Requirement: Assemble the first campfire
Runa’s hearth SHALL assemble at a fixed scale from the existing work progress.

#### Scenario: Place the ring and kindling
- **WHEN** Runa builds a campfire
- **THEN** stones appear in place before logs, without geometry scaling, and firelight and flame wait until the stop is ready

#### Scenario: Interrupt the work
- **WHEN** a player cancels, resumes or restarts construction
- **THEN** the visible pieces match current progress and only a successful completion spends timber

#### Scenario: Existing fires
- **WHEN** Runa adds a tent or the village uses a bonfire
- **THEN** the assembled ring stays full size and the village bonfire retains all parts
