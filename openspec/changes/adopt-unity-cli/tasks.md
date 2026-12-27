## Adoption

- [x] 1. Check isolation, dependency rejection and failed launch behavior with offline tests.
- [x] 2. Add the CLI launcher and make it the documented default for live Editor work.
- [x] 3. Verify a fresh launch, frame progression, Runa entry, captures, console and shutdown. Confirm source inputs and packaged checks stay intact.
- [x] 4. Use the same registry package files as the player build. See [migration evidence](../migrate-pipeline-to-project/tasks.md).

## Original adoption verification

- On 1bf40838 with the launcher changes, `python3 -B Tools/test_unity_editor.py` passed four offline cases. The production and OpenSpec tool suites passed 4 and 9 cases. Valley and production generation checks passed.
- A clean snapshot on macOS loaded Pipeline 1.2.0 from the verified archive with CLI 1.0.1 and Unity 6000.3.31f1. The source manifest, lock, scene and settings were unchanged. The managed terminal ended the Editor after the first launch returned. Holding the launch session open with the project lock fixed that lifecycle, and a second shell could drive it.
- In the opened Valley scene, `unity command job wait` observed frames 68 to 75. Submitted Play and Start as Runa through UI Toolkit as in #301. Reviewed 1280×720 title, River Meadow setup and gameplay captures. Frames 1144 to 1150 advanced in the world. The game-view capture warned about a potentially reused frame. The three screens were distinct. No errors since the initial console cursor. Restored tick and background overrides and closed gracefully with no unsaved scenes.
- These checks exercise the Editor. They do not measure physical input, phone hardware or a new packaged player. Existing release and packaged proof commands are unchanged.

## Direct worktree amendment

- [x] 5. Exercise direct targeting, busy worktrees, process mismatch and setup failure.
- [x] 6. Remove snapshot creation, isolate Editor preferences and document direct use.
- [x] 7. Check two launches, Library reuse, preference isolation, live Runa play, clean shutdown and packaged recovery.
- [x] 8. Ignore only the generated Package Manager UI settings file alongside existing local Unity metadata.

On adcc0337 with the direct launcher, two windowed launches used the same Library/ArtifactDB inode (1018671853). Duplicate launch refused. On the second launch status listed two instances. The scoped CLI matched the new PID and project. A normal Play → Start as Runa → Save returned a valid checkpoint. After graceful close and relaunch, Continue restored Runa at midday. Verified all six preference keys and the same worktree prefix through CLI script evaluation in each Editor. No errors after either initial console cursor. Both processes exited 0 without changes to tracked project settings, manifest or lock. Early terrain was cyan in one capture. A settled capture and the restored world rendered normally.

On cd7bb24a with the changes, ValleyBuild.ProofMac recovery passed at 390×844 and 844×390. Each player restored a current save and rejected a foreign build. Inspected both Title and HeroOpening pairs. Ran eight launcher tests, research, production and OpenSpec tool tests, all generator checks, coverage and strict validation. No physical device or WebGL gameplay run.
