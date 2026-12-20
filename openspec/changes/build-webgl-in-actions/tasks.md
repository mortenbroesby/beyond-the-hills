## Work

- [x] 1. Measure the exact image and toolchain on a free hosted runner.
- [x] 1a. Rehearse Linux packaging and browser checks with published player.
- [x] 2. Verify licensing and configure protected main-only access with owner authorization.
- [x] 2a. Verify the isolated runner login and seat return before considering cutover.
- [x] 2b. Test file and entitlement cleanup paths, fail closed without return confirmation.
- [x] 3. Prove a nonpublishing build, Linux packaging and browser checks.
- [x] 3a. Copy the container output as the runner user and confirm ZIP and browser checks.
- [x] 4. Cut over once, verify live release and rollback instructions.
- [x] 4a. Verify stale-run refusal, idempotent retry, restricted publishing permissions and the Mac fallback switch.
- [x] 4b. Verify named environment secret forwarding during an automatic push.

## Evidence

- [First image pull](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50637608907) took 110 seconds. The image reported 15,486,224,878 bytes. After removing unused SDKs and pulling, 89,603 MiB remained. Capacity varies by runner.
- [Linux replay](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50637914922) passed in 53 seconds after creating the missing export directory. It rejected a wrong version and a missing icon, then matched every unpacked file from Valley 39. Chrome screenshots showed v1.0.39 on loading, menu and Settings at 1000 × 660 and 390 × 844. This used a released Mac-built player.
- On 6657ebe plus this branch, 31 simulation groups passed with `dotnet run --project Tests -c Release`. Strict OpenSpec and cumulative coverage passed.
- [First hosted export](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50647795059) built WebGL in 208.8 seconds and left 70,711 MiB free. File-only license return exited 28. No package or deployment ran. The Mac license remained active. An empty main-restricted environment was verified before authorized account setup.
- Rehearsed file return, entitlement return, fallback after exit 28, rejection of silent success, stale tag refusal and retry of a released ZIP using local stub commands. GitHub accepted the queue property that local actionlint flagged.
- [Second trial](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50648874178) built in 197.8 seconds and confirmed entitlement return. Moving the root-owned directory failed on Linux.
- [Licensed trial](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50649749424) on 1b265cb passed in a 7m10s job. Unity exported in 198.7s with 70,697 MiB remaining. Entitlement return, unprivileged copy, packaging and both browser checks passed. Reviewed six screenshots of trial v1.0.3. The first runner’s seat remains unconfirmed.
- The owner requested a cutoff. Stopped the idle Mac agent after uploading 43 and moved its plist outside LaunchAgents before setting VALLEY_PUBLISHER to cloud. Release 45 includes all gameplay from 44. Only the build workflow and this spec changed between them. Leave 44 unpublished and preserve the original push numbers.
- [Final Mac deployment](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50650622124) succeeded on retry after Pages initially reported zero artifacts. Both domains served dff16e46. Against the actual releases API the order guard rejected 42 and accepted 45. Verified main-only environment branch policy, Mac license active and LaunchAgent unloaded.
- [Run 45](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50649748291/attempts/2) passed both checks but the reusable job received empty values. It stopped before activation or publication. Carry forward the gameplay on the next push.
- [Automatic push 46](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50651540763) passed in 7m38s on 30a4c1cc, including OpenSpec, simulation, protected activation, export (156.1s), confirmed return and browser checks. Free disk after disposal was 70,698 MiB. The [release ZIP](https://github.com/mortenbroesby/beyond-the-hills/releases/tag/valley-46-30a4c1cc) was 71,000,144 bytes. Separate release and Pages jobs published without the Mac. Both domains matched the released index and version. Replayed Tools/smoke-web.cjs against the public URL and visually checked all six loading, menu and Settings captures at 1000 × 660 and 390 × 844. Both showed v1.0.46. Phone testing used Chrome emulation.
- Mac mode passed checks with cloud jobs skipped on the first attempt of 45. Reviewed the rollback procedure in README. A live rollback was unnecessary. The Mac marker predates cutover, so set it to the last verified live number before restarting.
