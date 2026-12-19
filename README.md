# Beyond the Hills

A desktop settlement game in Godot 4.5.1 .NET and C#. The first playable build lets you decide which of two bakeries gets scarce timber. Both use the same sawmill and porter.

## Play

Open **Beyond the Hills.app** on macOS. No editor or SDK is needed for the exported build.

1. Bakery 1 is already ordered. Click **Build · Bakery 2** to make its site the priority. Each site needs three planks. Watch Marta fetch logs, turn them into planks at the mill and carry each plank to the chosen site.
2. Switch priority during a delivery. The porter returns the plank to the mill before taking the next order. **Cancel** suspends a site and keeps installed material there. Click its order again to resume.
3. **Stop logging** prevents new pickups. Existing goods can still arrive. **Resume logging** restarts work. Each plot changes from stakes to masonry, timber frame and finished bakery.

Drag to pan, scroll to zoom, click Marta or press F to follow, and press Home to centre. Space pauses. The speed control switches between normal and triple speed. **New valley** restarts immediately. Escape quits. Progress is session-only.

## Build and check

Use the .NET edition of Godot with the matching .NET export templates and .NET 8 SDK. From the project root, with the editor binary on your path as godot, run

```sh
dotnet run --project Tests
dotnet build Hills.csproj
godot --headless --import
godot
```

For the windowed interaction check and a macOS export, use an existing output directory outside the repository.

```sh
HILLS_CAPTURES="$HOME/Desktop" godot --script Tests/Play.gd
godot --headless --export-release macOS "$HOME/Desktop/Beyond the Hills.app"
```

Check export logs for errors and run the actual bundle. The local signature is for testing. There is no notarized distribution or tested Windows build yet.

## How the game works

- [Economy](Simulation/Economy.cs) runs at 60 ticks per simulated second with no Godot dependency. The game and [headless tests](Tests/Program.cs) compile the same code. A single worker handles one item at a time. One log becomes one plank for this first chain. That ratio is a tuning choice for the [updated brief](https://drive.google.com/file/d/1py32SLa493rhhaVCAGQQFAFMgwtBNoOs/view).
- [Valley](Valley.cs) runs the simulation, camera and picking. [Landscape](Landscape.cs) samples the same height function for terrain and feet. [Porter](Porter.cs) selects the illustrated walking sequence from travel direction and carried goods. [Hud](Hud.cs) reads real orders. The Godot test driver is excluded from the game.
- [Anno 1800's cart design](https://www.anno-union.com/devblog-pushing-carts/) makes a journey explain supply constraints. Here a player can cut supply and follow a stranded order. [Foundation](https://store.steampowered.com/app/690830/Foundation/) lets players guide development through areas and roads. Here the player chooses demand while the worker chooses a task. Free placement, road planning and worn paths still belong to future work.
- The [30 design decisions](game-design.md) remain the long-term direction. [Session 01](prototype.md) describes the retired study. This build has fixed plots and paths. No population management, bread production, expedition or save system yet.

## Art inputs

Original image-generation outputs in ArtWork use the owner's reference illustrations as visual direction. Valley is a 3 × 2 transparent sheet of 512 px cells for the shed, mill, bakery, frame, oak and firs. Yard uses 2 × 2 cells of 627 px for the vacant site, masonry, stores and riverbank. Grass is a repeatable meadow material. Godot imports the saved PNGs directly. Tree placement uses seed 391. No reference image is displayed by the game. MartaToward and MartaAway are original illustrated three-quarter views generated from the same character design using the village art as reference. Each transparent atlas has four 362 px walking frames per row. Rows show empty hands, a round log and a flat plank. The porter mirrors each view for westbound travel. Horizontal ground movement controls facing, so a change in elevation cannot flip the view. Frame-specific boot anchors hold the sprite on the path. The current paths use four diagonal directions. Additional bearings would need more views. The illustrated workshop occupants, smoke, waterwheel and painted stock are static scenery. Trust the counters, carried goods and building stages for live state.

## Directional porter verification

[Settlement](captures/Settlement.png) · [Neighbourhood](captures/Neighbourhood.png) · [Outbound](captures/Outbound.png) · [Before the bend](captures/Pickup.png) · [After the bend](captures/Follow.png) · [Plank](captures/Plank.png) · [Foundation](captures/Foundation.png) · [Completed bakery](captures/Bakery.png)

On 19 December 2026 the exported app passed the interaction check on macOS 13.7.8, Intel i5-7360U, Iris Plus 640, 8 GiB. Ran the bundled executable with the absolute path of Tests/Play.gd after --script, PATH limited to /usr/bin and /bin, and DOTNET_ROOT unset. The test checked the four diagonal bearings, both loaded walk cycles and the held pose between ticks. It picked the moving worker at three scales, selected the second plot, observed its first delivery, cancelled and resumed with materials retained, and completed it. Across 90 zoom frames at 1152 × 648, the median interval was 9.14 ms, p95 13.26 ms and maximum 31.37 ms. This measures a short run with one worker. No crowd benchmark, roof crossing, Windows, Apple Silicon or touch test has been performed. The foreground tree can obscure the worker. The worker has four poses per walk cycle and changes facing at the turn. Other figures inside the illustrated buildings remain static.
