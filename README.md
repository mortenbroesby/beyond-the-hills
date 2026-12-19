# Beyond the Hills

Build a Nordic settlement, send a hero beyond the river and bring a recipe home. The new biscuits let the hero reach the lookout. Your village continues after the summit.

![A working settlement in the Unity player](captures/Settlement.png)

## First valley

Choose **Play**. Open **Build**, select a workshop, tap the meadow and confirm **Build here**. Drag to move the map. Scroll, pinch or press + and – to zoom. **Home** returns to the hall.

1. Order a woodcutter and sawmill for renewable planks. Add a quarry, farm, windmill and bakery. The last two need more stone than you start with. Workers choose jobs, move one load at a time and return products to the hall.
2. Follow a villager in **People**. Select a building to prioritise or suspend it. Cancel an unfinished site to recover staged goods. Try **Road** between two busy points. Roads shorten trips and cannot cross building centres.
3. Scout with **Hero** and return for provisions. Take four bread for peaceful passage or two to fight. Combat starts paused. Strike, resume, dodge in the final 0.9 seconds before a blow, then strike again. You can retreat and try again.
4. Return from the old mill. Select the bakery and turn on biscuits. At four available bread the bakery can spend two on a ration. Send the hero with a biscuit to the lookout.

The top bar shows hall stock. **Goods** separates carried loads and materials held outside the hall. **Menu** includes motion, hints and restore. Autosave runs every minute of simulation time. Save before closing a browser tab. Keep using the same browser and address to continue. Each device has its own local valley. Starting over replaces the current game.

| Key | Action |
| --- | --- |
| Space | Pause or resume |
| B / R / H / G | Build / roads / hero / goods |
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

[Title](captures/Title.png) · [First valley](captures/Opening.png) · [Build menu](captures/Build.png) · [Construction](captures/Construction.png) · [Settlement](captures/Settlement.png) · [Close view](captures/Mill.png) · [Guardian](captures/Guardian.png) · [Lookout](captures/Lookout.png)

The [Mac proof](Assets/Play/PlayerProof.cs) drives production code with accelerated time and programmatic orders. It checks projection and picking, restores a delivery, crosses the bridge by combat, returns with the recipe and reaches the lookout. The [simulation checks](Tests/Program.cs) also cover different opening orders, supply shortages, road timing, conservation and recovery. These checks do not establish human playtime or iPhone performance.

## Scope and history

One fixed valley, eight inhabitants, six workshop types and one expedition route. The game has no audio, seasons, population growth or free-roaming character mode. Workers share directional art. Log and plank loads have dedicated poses. Other cargo uses the same illustrated goods as the inventory. The hero follows destinations. Roads are permanent. The [manual](game-design.md) separates the longer-term design from the [current game](game-design.md#implementation-index). See [art direction](art-direction.md) and [agent instructions](AGENTS.md).

The former Godot game is preserved on [archive/godot-main](https://github.com/mortenbroesby/beyond-the-hills/tree/archive/godot-main). The later crew checkpoint is on [archive/godot-crew](https://github.com/mortenbroesby/beyond-the-hills/tree/archive/godot-crew). Old saves are incompatible.

### Browser verification

A Chrome session at 844 × 390 used emulated touch over the LAN. It used the [illustrated menu](captures/WebBuild.png) to order a woodcutter, saved, returned to the title, reloaded and found the [unfinished site](captures/WebRestore.png) after Continue. It [built the other five workshops](captures/WebConstruction.png) at 6×, offered four loaves, returned with the recipe, enabled biscuits and [reached the lookout](captures/WebLookout.png). Returning to the hall, it [zoomed in](captures/WebVillage.png), zoomed out and [laid a road](captures/WebRoad.png). The game reported a route time change from 1.8 to 0.8 simulation seconds. The Mac run used combat. Physical iPhones and Safari remain unverified.
