## Boundaries

Supersede the test placement in build-webgl-in-actions. Run OpenSpec, simulation and Linux packaging plus desktop and phone browser replay on pull_request. Require all three GitHub Actions checks with a main ruleset and no new review requirement. Refresh existing PRs against main before merge. Do not execute candidate code with Unity credentials. Replay a checksum-pinned published player using the PR tools. This tests packaging and browser tooling, not candidate rendering. Keep manual diagnostics separate.

Keep valley.yml push numbering and serialization. Export, return the seat, package, publish, and compare the deployed identity and bytes. Those integrity checks prevent corrupt or stale delivery. Remove gameplay tests, browser downloads and test artifacts from release. Preserve the Mac fallback and no-cost standard runners.

Runs 43 and 47 failed when deploy-pages listed zero artifacts immediately after upload. Grant only the deployment job Actions read permission and poll its run for the uploaded ID and name before requesting deployment. Do not retry a deployment that may already have started.
The failed-only retry of 47 found two same-name artifacts. Give each attempt its own artifact name for upload, listing and deploy.
