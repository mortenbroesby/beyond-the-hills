## ADDED Requirements

### Requirement: Explicit Web configurations
The packaged Web commands SHALL choose their own profiles and preserve the release and measurement contracts.

#### Scenario: Release after performance selection
- **WHEN** ValleyBuild.Web runs with a release number
- **THEN** the browser opens the regular game, displays that version across loading, title and Settings, and the package includes its loading art, icon, data and executable files

#### Scenario: Packaged measurement
- **WHEN** ValleyBuild.ProfileWeb runs
- **THEN** the separate development export starts the Building rush workload and produces its frame, memory and checkpoint measurements
