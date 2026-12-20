## ADDED Requirements

### Requirement: Independent WebGL release

The project SHALL build and publish tested main pushes on standard hosted runners without laptop access or additional paid services.

#### Scenario: Capacity trial

- **WHEN** the unlicensed probe runs
- **THEN** report disk and check the pinned Unity editor and WebGL tools without credentials or publication

#### Scenario: Protected build

- **WHEN** a pull request or failed check runs
- **THEN** no Unity credentials or release privileges reach its code
- **WHEN** a trusted licensed trial succeeds
- **THEN** the browser loads the versioned WebGL output in both layouts without publishing

#### Scenario: Cutover

- **WHEN** cloud publication is enabled after trial and the local publisher has stopped
- **THEN** release the tested ZIP once in order and verify the tag, loader, menu, Settings and public version agree
- **WHEN** a build fails or an older run retries
- **THEN** preserve the newer working deployment and support a single-publisher rollback

#### Scenario: Independent rehearsal

- **WHEN** a pinned existing release is replayed without editor credentials
- **THEN** Linux packaging rejects mismatched versions or missing assets and a browser loads the repacked game in both layouts with screenshots, without claiming a new build

#### Scenario: Runner seat lifecycle

- **WHEN** a main-only trial requests a Unity Personal seat
- **THEN** only the activation and return steps receive the account credentials, activation failure blocks export and the runner attempts to return its own seat even after an unsuccessful export

### Requirement: Ordered independent publication

The main push workflow SHALL retain its sequence number and send only browser-tested ZIPs to a separate publishing job.

#### Scenario: Retry and overtaking

- **WHEN** a publisher sees a later Valley release
- **THEN** it refuses to replace it with an older run
- **WHEN** a retry finds its own published release
- **THEN** reuse that ZIP and verify its version and source before deployment

#### Scenario: Recovery

- **WHEN** cloud publishing is paused for rollback
- **THEN** the checks can still succeed without requesting a runner seat or creating a release, allowing the existing Mac queue to resume

#### Scenario: Entitlement cleanup

- **WHEN** the licensing client cannot return a file-based license
- **THEN** the isolated license cleanup step can use the runner account to return its entitlement without running project code with credentials
- **WHEN** no return can be confirmed
- **THEN** the workflow fails without releasing the game or printing license logs

#### Scenario: Container-owned output

- **WHEN** Unity exports into a directory owned by the container
- **THEN** the regular runner user can package a readable copy without privileged ownership changes

#### Scenario: Main workflow licensing

- **WHEN** a trusted main push calls the WebGL workflow
- **THEN** explicitly request only the two named Unity secrets from the protected environment and reject missing values before running the editor container
