## Why

Make Unity CLI the standard way to run and inspect the game in a live Mac Editor. Issue #301 verified Play Mode but a direct Pipeline registry restore required Hub authentication.

## What Changes

- Provide one repository launcher for the current worktree, pinned Editor and verified Pipeline package.
- Document CLI commands, isolation and cleanup. Exercise failure paths without a Unity seat.
- Preserve decision 27 controls, player dependencies, same-build saves and packaged acceptance checks.

## Capabilities

### New Capabilities

- `editor-workflow`: Prepare and target an isolated live Unity Editor.

## Impact

Developer tooling and instructions only. No player or deployment changes.

## Direct worktree amendment

The owner approved removing snapshots after #311. Reuse the current worktree and Library. Scope normal Editor checkpoints and preferences per worktree. Preserve player keys, builds and decision 27 controls.
