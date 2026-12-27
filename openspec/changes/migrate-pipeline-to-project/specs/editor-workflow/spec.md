## ADDED Requirements

### Requirement: Verify project-owned Pipeline before cutover
The workflow SHALL require the reviewed package pair to resolve in the interactive Mac Editor and the protected Linux WebGL build before replacing the launcher dependency.

#### Scenario: Explicit non-publishing WebGL verification
- **WHEN** a maintainer selects the fixed Pipeline candidate on a manual main build
- **THEN** only the disposable game export receives it, the job verifies the expected package and lock, and the runner returns its seat without publication

#### Scenario: Normal build and failed verification
- **WHEN** the build is a push or the candidate is not selected
- **THEN** the committed packages are used unchanged
- **WHEN** the candidate differs or fails to restore
- **THEN** the verification fails and the existing launcher remains available

#### Scenario: Registry cutover
- **WHEN** both clean imports succeed and the verified package files ship in the project
- **THEN** the launcher uses those files without an injected local dependency and still targets only its own isolated project
- **AND** the temporary probe is removed and neither player exposes a Pipeline command server
