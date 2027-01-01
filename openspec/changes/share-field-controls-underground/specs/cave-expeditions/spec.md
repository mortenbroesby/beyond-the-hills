## ADDED Requirements
### Requirement: Shared field controls underground
The expedition SHALL render the same field shortcut row, action face and walking figure as the outdoor phone interface.

#### Scenario: Cross the threshold
- **WHEN** Runa enters a gallery
- **THEN** Pack stays first, Actions and Chart share its row, and Back returns without movement

#### Scenario: Stop at a seam
- **WHEN** Runa approaches a seam, loose rock, ladder or shop
- **THEN** the contextual action occupies the outdoor action row above the unchanged shortcuts
- **AND** work requires a press, pause disables work and moving can interrupt extraction
