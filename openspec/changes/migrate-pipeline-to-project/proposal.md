## Why

Issue #301 requests one project-owned Unity Pipeline dependency. The existing launcher downloads and injects its own package because interactive registry restore failed. Confirm the Mac and licensed Linux paths before removing that protection.

## What Changes

- Verify an exact, reviewed candidate manifest and lock in the existing protected WebGL build without publication.
- Verify Hub-backed interactive restore and CLI control on the same pair.
- After both gates pass, move Pipeline to Packages and retire the launcher injection and temporary verification inputs.

## Capabilities

### New Capabilities

- `editor-workflow`: Extend the active adopt-unity-cli workflow with checked registry restoration.

## Impact

Developer tooling, package resolution, build verification and instructions. Decision 27 gameplay controls, production behavior, checkpoint format, runtime automation settings and deployment policy remain unchanged.
