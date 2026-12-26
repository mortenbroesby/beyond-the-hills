Replace the maximum backlog with one pending main run. Preserve active Unity seat cleanup and any publication already underway. Check the current main SHA before spending a build, again before release and before an automatic Pages deployment. A stale run skips publication successfully. A failed or invalid lookup must stop delivery. Keep explicit Pages dispatch, isolated build trials and version ordering intact. The optional Mac publisher should select only the current main run and recheck after building. Never install or enable it as part of this change.

## Continuous delivery amendment

This supersedes the exact-tip rule after export for cloud runs. Require the exact tip before starting. At release and automatic Pages deployment, verify the built commit is still an ancestor of main and check version order, including drafts. Retain the single active release, latest pending push, immutable package checks, seat return, independent manual trials and Mac fallback rules.

Use a main push cache of project Library files including imported artifacts, shaders and Bee incremental outputs. Partition by pinned editor, platform, packages and project settings. Keep disposable containers, licensing state and exports out of the cache. Overlap image acquisition with cache restoration. Record cold and warm timings separately against runs 246–248 and 250. A five-minute build is a target to measure.

The development gallery reads the deployed version manifest and public main push queue independently. Avoid credentials and distinguish an empty queue from unavailable data. Keep the indicator outside the game.
