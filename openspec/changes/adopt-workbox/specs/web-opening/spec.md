## ADDED Requirements
### Requirement: Workbox runtime delivery
The web game SHALL use a locally bundled Workbox strategy for immutable game files on demand.

#### Scenario: An existing player returns
- **WHEN** Workbox takes control with previous game assets in storage
- **THEN** it reuses matching entries without downloading unselected artwork, keeps version checks live and retrieves missing content normally

#### Scenario: Cache access fails
- **WHEN** browser storage is blocked
- **THEN** the player can still load through ordinary requests

#### Scenario: Worker takes half a second to install
- **WHEN** initial registration takes longer than 350 ms but completes within one second
- **THEN** the menu remains interactive and Workbox controls the engine download, with an independent timeout if control never arrives
