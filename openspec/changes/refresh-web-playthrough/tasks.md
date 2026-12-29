## Implementation and verification

- [x] 1. Share title readiness and current input positions, then align stale navigation with the running build.
- [x] 2. Run settings-web and screens-web against the ordinary local WebGL build with both input modes, inspect captures and run strict validation and coverage.

## Verification

Built the ordinary WebGL player locally with ValleyBuild.Web at dc60ea73 plus these test-only changes. Served Builds/Web on loopback. Ran node Tools/settings-web.cjs and node Tools/screens-web.cjs using Chrome and playwright-core. Both passed with mouse at 1280×720 and emulated touch at 390×844, including preferences after resize and reload, the guide, River Meadow, shelter, cart, planner, pack, Village, daily report, scrolling All projects, cottage preview and Research. Desktop also checked Escape and B. Inspected local captures under Builds/Refactor/nav4-settings and Builds/Refactor/nav5-screens. No runtime bridge, physical phone test or deployment.

Ran node --check on all three scripts, openspec validate --all --strict and python3 Tools/check-openspec.py origin/main. The browser checks use the two documented viewport sizes and visual heuristics. Continue inspecting captures when layouts or palettes change.
