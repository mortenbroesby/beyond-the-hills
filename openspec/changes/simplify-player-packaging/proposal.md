## Why

Direct Unity CLI Mac Proof on 704678e3 passed recovery with the tracked settings. It ignored VALLEY_RELEASE=331 and produced version 1.0. Keep the release entry points and remove the duplicate settings they write on every build.

## What Changes

Use the tracked Valley scene, global scene list and player settings. Reject a missing or incorrect opening scene. Scope version overrides to packaging. Keep profile selection, shader checks, Web artwork and output contracts.

## Impact

Editor tooling only. Decisions 27 and 30 retain controls and version display. No workflow, account policy, runtime or deployment changes.
