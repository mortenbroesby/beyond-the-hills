## Work

- [x] 1. Measure the exact image and toolchain on a free hosted runner.
- [x] 1a. Rehearse Linux packaging and browser checks with published player.
- [ ] 2. Verify licensing and configure protected main-only access with owner authorization.
- [ ] 3. Prove a nonpublishing build, Linux packaging and browser checks.
- [ ] 4. Cut over once, verify live release and rollback instructions.

- [x] 2a. Verify the isolated runner login and seat return before considering cutover.
- [ ] 4a. Verify stale-run refusal, idempotent retry, restricted publishing permissions and the Mac fallback switch.
- [x] 2b. Test file and entitlement cleanup paths, fail closed without return confirmation.
## Evidence

- [First image pull](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50637608907) took 110 seconds. The image reported 15,486,224,878 bytes. After removing unused SDKs and pulling, 89,603 MiB remained. Capacity varies by runner.
- [Linux replay](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50637914922) passed in 53 seconds after creating the missing export directory. It rejected a wrong version and a missing icon, then matched every unpacked file from Valley 39. Chrome screenshots showed v1.0.39 on loading, menu and Settings at 1000 × 660 and 390 × 844. This used a released Mac-built player.
- On 6657ebe plus this branch, 31 simulation groups passed with `dotnet run --project Tests -c Release`. Strict OpenSpec and cumulative coverage passed. No changes to the Mac or live deployment. Next decision is authorizing an eligible Unity license for isolated CI.

- [First hosted export](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50647795059) built WebGL in 208.8 seconds and left 70,711 MiB free. File-only license return exited 28. No package or deployment ran. The Mac license remained active. An empty main-restricted environment was verified before authorized account setup.
- Rehearsed file return, entitlement return, fallback after exit 28, rejection of silent success, stale tag refusal and retry of a released ZIP using local stub commands. Confirm the corrected return on the real runner before cutover. The local actionlint version flags GitHub's documented queue property. Validate in Actions.
- [Second trial](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50648874178) built in 197.8 seconds and confirmed entitlement return. Moving the root-owned directory failed on Linux.
- [ ] 3a. Copy the container output as the runner user and confirm ZIP and browser checks.
