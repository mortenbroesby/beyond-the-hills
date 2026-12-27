## Context

Hub authentication and the project-owned Pipeline dependency landed in #311. A fresh copy now duplicates the session worktree, forces a new import and hides subsequent source edits.

## Decisions

Launch the installed Mac Editor with the audio wrapper directly at the launcher repository root. Read its pinned version, wait for CLI readiness and check the returned project and process before opening Valley. Refuse an occupied worktree. Only stop a process started here on failure. Keep the Editor attached until it exits.

Use a stable Editor-only prefix derived from the absolute Assets path for normal checkpoints and preferences. Hints already follow the checkpoint prefix. Keep packaged keys and the dedicated profiling and proof routes. Preserve same-build validation and never migrate older saves.

## Risks / Trade-offs

An Editor can edit real files. Check status and preserve local work. Close before a batch build in the same project. Keep captures in ignored Builds. A moved worktree starts with a new preference namespace.

The windowed Editor writes ProjectSettings/PackageManagerSettings.asset with default registry and UI state. Ignore that generated file while retaining tracked manifest, lock and game settings.
