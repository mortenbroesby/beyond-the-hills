## ADDED Requirements

### Requirement: Latest main delivery
Automatic delivery SHALL skip superseded main commits while preserving the original run number and publisher safety.

#### Scenario: Several merges during one export
- **WHEN** B and then C arrive while A holds the Unity license
- **THEN** A can return its license, B is replaced by C and A cannot begin publishing after it observes C

#### Scenario: Older build or retry
- **WHEN** the current main no longer matches an automatic candidate before build, release or Pages deployment
- **THEN** skip that work and do not overwrite a newer deployment

#### Scenario: Status is unavailable
- **WHEN** a publisher cannot resolve the current main commit
- **THEN** fail without publishing

#### Scenario: Mac fallback
- **WHEN** the backup publisher wakes with several queued pushes
- **THEN** only the successful current main push is eligible and a newer push during export prevents publication of that export
