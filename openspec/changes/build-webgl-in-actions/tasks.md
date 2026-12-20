## Work

- [x] 1. Measure the exact image and toolchain on a free hosted runner.
- [x] 1a. Rehearse Linux packaging and browser checks with published player.
- [ ] 2. Verify licensing and configure protected main-only access with owner authorization.
- [ ] 3. Prove a nonpublishing build, Linux packaging and browser checks.
- [ ] 4. Cut over once, verify live release and rollback instructions.

- [ ] 2a. Verify the isolated runner login and seat return before considering cutover.
- [ ] 4a. Verify stale-run refusal, idempotent retry, restricted publishing permissions and the Mac fallback switch.
- [ ] 2b. Test file and entitlement cleanup paths, fail closed without return confirmation.
## Evidence

- [First image pull](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50637608907) took 110 seconds. The image reported 15,486,224,878 bytes. After removing unused SDKs and pulling, 89,603 MiB remained. Capacity varies by runner.
- [Linux replay](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50637914922) passed in 53 seconds after creating the missing export directory. It rejected a wrong version and a missing icon, then matched every unpacked file from Valley 39. Chrome screenshots showed v1.0.39 on loading, menu and Settings at 1000 × 660 and 390 × 844. This used a released Mac-built player.
- On 6657ebe plus this branch, 31 simulation groups passed with `dotnet run --project Tests -c Release`. Strict OpenSpec and cumulative coverage passed. No changes to the Mac or live deployment. Next decision is authorizing an eligible Unity license for isolated CI.
