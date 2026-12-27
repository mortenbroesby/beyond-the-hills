## Order
- [x] 1. Diagnose CLI authentication and verify supported local access.
- [x] 2. Select explicit profiles and exercise the release package and browser views.
- [ ] 3. Verify browser performance records and Mac profile isolation.
- [ ] 4. Document commands, evidence, limits and next steps.

## Local verification

Unity CLI 1.0.1 listed all five assets with `unity build --list-profiles`. Standalone sign-in remains unverified. A sample of `unity auth status --non-interactive` showed a keychain read. The macOS prompt still required the login keychain password after Allow. I stopped the waiting process. Retry that command when the owner can unlock the item locally. Both Web builds ran through the Hub-authenticated 6000.3.31f1 Editor without that step.

Web checks used the implementation on the e1ef3b85 game with the batch launcher. With `VALLEY_RELEASE=318` and `-activeBuildProfile "Assets/Settings/Build Profiles/Web Performance.asset" -executeMethod ValleyBuild.Web`, the Editor had VALLEY_PROFILE and the exported player had neither VALLEY_PROFILE nor DEVELOPMENT_BUILD. The build logged `Built Builds/Web`. The number was local only.

Ran Tools/package-web.sh on a copy with BSD sed syntax for in-place editing. Its version, artwork and executable checks passed. The ZIP passed `unzip -tq`. Tools/smoke-web.cjs passed in Chrome without console errors. Inspected loading, menu and Settings at 1000×660 and emulated 390×844. All six showed v1.0.318. No publication or physical phone test.
