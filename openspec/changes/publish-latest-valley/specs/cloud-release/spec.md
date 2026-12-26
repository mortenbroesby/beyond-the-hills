## ADDED Requirements

### Requirement: Latest main delivery
Automatic cloud delivery SHALL publish completed eligible builds in increasing order and keep only the latest waiting main push.

#### Scenario: Several merges during one export
- **WHEN** B and then C arrive while A holds the Unity license
- **THEN** A finishes, returns its seat and publishes if still on main and newer than the existing releases
- **AND** C replaces B in the queue

#### Scenario: Older build or retry
- **WHEN** a queued commit is stale before export, a completed commit left main, or a later release or draft exists
- **THEN** skip the stale export or block the ineligible publication without overwriting a newer version

#### Scenario: Status is unavailable
- **WHEN** a publisher cannot verify the main history or release order
- **THEN** fail without publishing

#### Scenario: Mac fallback
- **WHEN** the backup publisher wakes with several queued pushes
- **THEN** only the successful current main push is eligible and a newer push during export prevents publication of that export

### Requirement: Incremental cloud builds
The cloud publisher SHALL reuse compatible Unity project intermediates on trusted pushes only.

#### Scenario: Warm or cold runner
- **WHEN** a matching cache is available
- **THEN** reuse imported assets and incremental build files in a fresh editor and package only the current export
- **WHEN** the cache is absent
- **THEN** build from source with the same licensing, packaging and integrity checks

### Requirement: Development gallery delivery status
The gallery SHALL show the deployed version separately from active and pending runs.

#### Scenario: Queue changes
- **WHEN** a visitor opens the gallery or refreshes its status
- **THEN** show public live, active and waiting versions and mark unavailable data explicitly
