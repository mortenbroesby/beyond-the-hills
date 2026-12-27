## Context

The Hub install root can differ from the actual Editor path. The current CLI supports an explicit app path. A normal registry install failed during import on the publisher Mac. A local package from Unity worked.

## Goals / Non-Goals

Make the CLI workflow reproducible from the current files, including uncommitted changes. Keep release inputs free of editor automation. Retain the Mac audio workaround. Leave packaged builds and browser checks independent.

## Decisions

Launch a fresh snapshot under ignored Builds, with a unique product name and explicit project target. Use the Editor version declared in ProjectSettings. After the two migration gates in migrate-pipeline-to-project, use the same registry manifest and generated lock as the main project. Retire the separate checked download introduced by #304. Verify readiness and open the game scene before reporting success. Agents and developers use the official CLI for subsequent commands.

## Risks / Trade-offs

Snapshots cost an import and do not synchronize with later edits. Document how to relaunch and keep captures. A failed launch may leave an Editor open. Report the exact project for diagnosis and cleanup. Never stop another session. Do not configure runtime Pipeline or change global Hub settings.
