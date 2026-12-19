# Beyond the Hills

[Play Beyond the Hills](https://beyond-the-hills.vercel.app/) in a browser. On iPhone, open the link in Safari and turn the phone sideways.

Grow a Nordic village from a single hall. Follow eight villagers from their first timber delivery to the bakery's first four loaves. Keep building and refine the routes as your settlement grows.

![A working settlement in the Unity player](captures/Settlement.png)

## First valley

Choose **Play**. Open **Build**, select a workshop, tap the meadow and confirm **Build here**. Drag to move the map. Scroll, pinch or press + and – to zoom. **Home** returns to the hall. Zoom out to see the [wider valley](captures/Valley.png). The 49 × 49 grid extends across the river. Build on either bank and watch workers take the bridge. Roads stay on land except at that crossing.

1. Order a woodcutter and sawmill for renewable planks. Add a quarry, farm, windmill and bakery. The last two need more stone than you start with. Workers choose jobs, move one load at a time and return products to the hall.
2. Follow a villager in **People**. Select a building to prioritise or suspend it. Cancel an unfinished site to recover staged goods. Try **Road** between two busy points. Roads shorten trips and cannot cross building centres.
3. Bring four loaves to the hall to unlock biscuits. Select your bakery and enable biscuits. The bakery uses two loaves per batch when at least four are available. The settlement continues after this milestone.

The top bar shows hall stock. **Goods** separates carried loads and materials held outside the hall. **Menu** includes motion, hints and restore. Autosave runs every minute of simulation time. Save before closing a browser tab. Keep using the same browser and address to continue. **Every new build starts fresh.** Continue and restore work only in the same build on the same device and browser. Starting over replaces the current game.

| Key | Action |
| --- | --- |
| Space | Pause or resume |
| B / R / G | Build / roads / goods |
| Esc or secondary click on map | Back |
| F3 / F5 | Frame and simulation readout / save in desktop player |

## Build and check

Use Unity 6000.3.31f1 with Mac and Web support and .NET 8 for the independent simulation tests. Open the repository root in Unity, load Assets/Valley.unity and press Play. The scene starts through [ValleyGame](Assets/Play/ValleyGame.cs). Use **Valley → Build Mac** or **Valley → Build Web** with the corresponding platform selected. For unattended builds, close the project in the Editor and set U to the Unity executable.

```sh
dotnet run --project Tests -c Release
"$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod ValleyBuild.Mac -logFile /tmp/hills-mac.log
"$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget WebGL -executeMethod ValleyBuild.Web -logFile /tmp/hills-web.log
```

Open `Builds/Mac/Beyond the Hills.app`. For an automated player run with separate saves and a visible graphics session, use the following command and check the log for `VALLEY PASS`.

```sh
"Builds/Mac/Beyond the Hills.app/Contents/MacOS/Beyond the Hills" -valleyProof "$PWD/Builds/Proof" -logFile /tmp/hills-proof.log
```

Serve the web export over HTTP. On a trusted network, run `python3 -m http.server 8874 --bind 0.0.0.0 --directory Builds/Web` and open the Mac's LAN address on port 8874. Use landscape on phones. The WebGL player shares the Mac game's C# and art. There is no native iOS package or cloud sync.

## Captures

[Title](captures/Title.png) · [First valley](captures/Opening.png) · [Build menu](captures/Build.png) · [Construction](captures/Construction.png) · [Settlement](captures/Settlement.png) · [Close view](captures/Mill.png) · [Constructed road](captures/Road.png)

The [Mac proof](Assets/Play/PlayerProof.cs) drives production code with accelerated time and programmatic orders. It checks projection and picking, restores a delivery, unlocks biscuits at the hall, produces a batch and builds a road. The [simulation checks](Tests/Program.cs) also cover different opening orders, supply shortages, road timing, conservation and recovery. These checks do not establish human playtime or iPhone performance.

## Scope and history

One fixed valley, eight inhabitants, six workshop types and an open-ended bakery goal. The game has no audio, seasons, population growth or free-roaming character mode. Workers share directional art. Log and plank loads have dedicated poses. Other cargo uses the same illustrated goods as the inventory. Heroes and expeditions are deferred. The previous implementation remains in [the earlier revision](https://github.com/mortenbroesby/beyond-the-hills/tree/3dc60ee). Roads are permanent. The [manual](game-design.md) separates the longer-term design from the [current game](game-design.md#implementation-index). See [art direction](art-direction.md) and [agent instructions](AGENTS.md).

The former Godot game is preserved on [archive/godot-main](https://github.com/mortenbroesby/beyond-the-hills/tree/archive/godot-main). The later crew checkpoint is on [archive/godot-crew](https://github.com/mortenbroesby/beyond-the-hills/tree/archive/godot-crew). Old saves are incompatible.

### Browser verification

At 844 × 390 in landscape, use touch to place a woodcutter. Save, return to the title, reload and continue. Check Buildings for the site. Order the five remaining workshops and run at 6×. Enable biscuits after four loaves reach the hall. Zoom in and out and lay a road. Check the hall, settlement and the far bank on an iPhone before drawing conclusions about device performance.

## Publishing

Each push to main runs [simulation checks](.github/workflows/valley.yml). A [Mac LaunchAgent](Tools/release-mac.sh) reads the successful push runs in order every 90 seconds, checks the commit belongs to main, builds the Unity Web player in its own directory, and publishes a versioned ZIP as a [release](https://github.com/mortenbroesby/beyond-the-hills/releases). A [Pages workflow](.github/workflows/pages.yml) publishes the ZIP from the main branch workflow. Check [the live version](https://mortenbroesby.github.io/beyond-the-hills/version.json) against the release. Saves are local to the browser and site address.

The Mac must be awake, signed in to GitHub CLI and licensed for the specified Unity Editor with Web support. Work queues while the Mac sleeps. Only trusted contributors should have permission to change main. Unity imports and executes project code under the signed-in Mac user. Pull request branches are excluded. No Unity credentials are copied to GitHub.

Run `Tools/install-releases.sh` on the designated Mac after reviewing changes to the publisher. Its installed copy, build log, releases.log, queue state and disposable build workspace live in `~/Library/Application Support/Beyond the Hills/Release`. For failed Pages uploads, rerun the failed workflow in GitHub Actions. Publication waits for the deployed version before moving on. Stop the agent with `launchctl bootout gui/$UID/dk.broesby.beyondthehills.publish` and remove its plist from `~/Library/LaunchAgents` to disable it on login.
