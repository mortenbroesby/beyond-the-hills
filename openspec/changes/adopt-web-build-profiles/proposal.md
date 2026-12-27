## Why

Mac now selects an explicit Unity 6 build profile. The Web builder still chooses development mode and measurement symbols by hand. Keep each variant independent of the last selected Editor profile.

## What Changes

Use Web and Web Performance profiles through existing entry points. Keep all Mac profiles, release numbering, shader validation, Web template, artwork, package checks and automation interfaces. Diagnose local CLI authentication separately without storing account data.

## Impact

Build configuration only. Decisions 27 and 30 retain controls and the versioned opening. No deployment, publication or new CI workflow.
