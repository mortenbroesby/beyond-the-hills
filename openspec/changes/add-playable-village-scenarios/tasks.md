## 1. Playable settlements

- [x] 1.1 Exercise starting state, actual building and powered production.
- [x] 1.2 Add title navigation and temporary checkpoint isolation.
- [x] 1.3 Check phone layouts, retry, exit, regular save, simulation and docs.

## Evidence

- Full Release suite and --scenarios passed. Checked real board and gear production, increasing battery charge, six completed sites within 120 simulation seconds, occupied homes and planning.
- ValleyBuild.Mac and the scenarios player proof passed at 390×844, 844×390 and 1280×800. Started each through title Settings. Checkpoint, Retry and Exit trial restored the original ordinary two-person village. Checked the full title and play layouts for detached controls. See [captures/Scenarios](https://github.com/mortenbroesby/beyond-the-hills/tree/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scenarios).
- A first test correctly rejected a village with guest residents and no square. The fixture now builds its square first and checks the admission invariant.
- No physical phone or WebGL run. These are temporary snapshots with ordinary weather and finite orders. Long-run balance and device performance are outside this check.
