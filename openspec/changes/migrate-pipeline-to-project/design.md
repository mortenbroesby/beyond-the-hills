## Context

Two clean Mac batch imports agree on Pipeline 1.2.0 and its lock. An interactive launch failed at the authenticated download. Pull request replay uses an older export. Only protected main can use the licensed Linux image.

## Goals / Non-Goals

Prove both restore paths on reviewed inputs before making them mandatory. Do not enable a runtime server, expose credentials to PR code, publish test builds or add another deployment route.

## Decisions

1. Add a temporary boolean to the existing manual Build WebGL job. Apply a fixed reviewed package delta to the disposable export before seat activation. Require matching input and output digests and evidence of registry import. Preserve main-only execution, pinned image, cold manual builds, seat return, and push-only cache and artifact handling. No arbitrary refs or URLs.
2. On the Mac verify the authenticated windowed route from an empty project Library and separate package cache. Test the launcher against the same dependency pair. Check actual controls, frame progression, console, captures and clean shutdown. Keep independent save namespaces and explicit worktree targeting.
3. After successful verification commit the generated registry lock and manifest in their standard locations. Remove the temporary verification path and snapshot-only download. Adapt tests and instructions, including the active editor-workflow scenarios. Keep packaged proof checks.

## Risks / Trade-offs

A stale account may allow batch restoration but block the windowed Editor. A modified package pair invalidates prior evidence. Leave the existing launcher in service if either gate fails. Roll back the cutover together if a player regression occurs.

## Launch path after authentication

With Hub authenticated, the CLI 1.0.1 open command waited on a separate macOS Keychain dialog before starting an Editor. Launch the versioned app executable with the repository audio wrapper, wait for the CLI to report that exact project ready, and use CLI commands to open the scene and control Play Mode. Avoid changing CLI credentials or machine Keychain policy. Keep the launcher alive for the lifetime of the Editor it starts. Report readiness failures without advertising an unverified target.
