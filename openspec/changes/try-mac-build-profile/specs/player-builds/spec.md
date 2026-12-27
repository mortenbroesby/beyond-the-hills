## ADDED Requirements

### Requirement: Isolated Mac verification configuration
The Mac proof build SHALL run the existing packaged checks without changing the ordinary player.

#### Scenario: Explicit profile build
- **WHEN** a developer builds the Mac proof configuration
- **THEN** the player opens Valley and runs the recovery journey using isolated saves

#### Scenario: Ordinary player after verification
- **WHEN** the developer subsequently builds the ordinary Mac player
- **THEN** it retains its version and application identifier and excludes proof and profiling entry points

#### Scenario: Measurement after selecting proof
- **WHEN** a developer runs ProfileMac with Mac Proof selected
- **THEN** the development build starts measurement without the proof runner

#### Scenario: Performance configuration in the Editor
- **WHEN** Mac Performance is selected during live editing
- **THEN** Play mode retains normal controls and does not start packaged measurement or replace Editor save preferences
