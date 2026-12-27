## ADDED Requirements

### Requirement: Equivalent worker deformation
The village SHALL retain the existing worker silhouettes, clothing, grips and work timing when delegating deformation to Unity.

#### Scenario: A worker lifts a log
- **WHEN** a resident walks and carries a log
- **THEN** the hands track the original grip, with the same pose and readable clothing

#### Scenario: Returning to work
- **WHEN** a camera turn or settlement reload brings workers into view
- **THEN** each visible worker shows the current pose and goods on the first frame

### Requirement: Durable worker checks
The proof suite SHALL exercise worker visibility and carrying through existing gameplay journeys without separate trial benchmarks.

#### Scenario: Focus on one part of a crowded village
- **WHEN** the crowd proof zooms in
- **THEN** the renderer skips pose requests for workers outside the view and the journey can resume at the previous zoom
