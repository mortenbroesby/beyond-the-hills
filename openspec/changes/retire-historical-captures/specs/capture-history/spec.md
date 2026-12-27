## ADDED Requirements

### Requirement: Historical capture access
The repository SHALL preserve access to earlier visual evidence through Git.

#### Scenario: Opening an old proof
- **WHEN** a reader follows a retired local capture link
- **THEN** it points to the same tracked object at the preserved revision

#### Scenario: Fresh checkout
- **WHEN** a contributor checks out the cleaned tree
- **THEN** retired media are absent and game assets and non-media evidence remain
