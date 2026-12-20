## ADDED Requirements

### Requirement: Test before merging

The repository SHALL require tests before merge and serialize delivery independently.

#### Scenario: Pull request

- **WHEN** a pull request targets main
- **THEN** require OpenSpec coverage, simulation and release-fixture packaging with both browser layouts without Unity secrets or publication rights

#### Scenario: Main delivery

- **WHEN** a merge reaches main in cloud mode
- **THEN** build and publish in order without rerunning tests and verify the live version on both domains

#### Scenario: Pages indexing delay

- **WHEN** Pages upload succeeds before its metadata is listed
- **THEN** wait for the exact artifact of this run with a bounded timeout before requesting deployment

#### Scenario: Deployment retry

- **WHEN** a failed deployment job reruns within the same workflow run
- **THEN** select only this attempt’s upload even if earlier uploads still exist
