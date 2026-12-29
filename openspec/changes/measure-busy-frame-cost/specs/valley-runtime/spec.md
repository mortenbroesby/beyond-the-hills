## ADDED Requirements

### Requirement: Matched busy frame attribution
The performance player SHALL support a separate repeatable comparison with no changes to ordinary gameplay or existing profile modes.

#### Scenario: Compare a busy village
- **WHEN** a Mac or Web performance player runs the frame comparison
- **THEN** normal rendering brackets the two camera controls with identical starting workloads and frame counts
- **AND** each sample pairs wall time with tick and refresh work from that frame and reports slow frames, allocations and progress

#### Scenario: Reject invalid evidence
- **WHEN** a window is missing or progression differs
- **THEN** the comparison fails and cannot be reported as a successful matched run
