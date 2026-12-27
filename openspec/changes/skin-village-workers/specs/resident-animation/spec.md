## ADDED Requirements

### Requirement: Equivalent worker deformation
The village SHALL retain the existing worker silhouettes, clothing, grips and work timing when delegating deformation to Unity.

#### Scenario: A worker lifts a log
- **WHEN** a resident walks and carries a log
- **THEN** the hands track the original grip, with the same pose and readable clothing

#### Scenario: Returning to work
- **WHEN** a camera turn or settlement reload brings workers into view
- **THEN** each visible worker shows the current pose and goods on the first frame
