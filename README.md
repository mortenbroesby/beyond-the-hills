# Beyond the Hills

A desktop settlement game in Godot 4.5.1 .NET and C#. The first playable build lets you decide which of two bakeries gets scarce timber. Both use the same sawmill and porter.

[Game manual](game-design.md) · [Nordic art direction](art-direction.md) · [Decision and status index](game-design.md#implementation-index) · [Agent instructions](AGENTS.md) · [Proposed sandbox](game-design.md#the-mill-beyond-the-bridge)

The goal is to supply expeditions that change how the town works. **Today you can build two bakeries.** The sites and paths are fixed. Baking, hero travel, population management and saving are still ahead.

## Play

Open **Beyond the Hills.app** on macOS. No editor or SDK is needed for the exported build.

Choose **Play** on the [title screen](captures/Title.png). Bakery 1 is already ordered. Select a site on the map or open **Buildings** (B) to inspect a location. Choose **Build** for Bakery 2 to give it priority. **Prioritise** redirects future work. **Suspend** keeps installed planks. The [guided walk](game-design.md#play-today) explains what happens to a plank already in transit.

Open **Goods** (G) to see available stock, cargo and use. The top strip shows up to four resources. Select the woodcutter to stop or resume logging. Select the sawmill to inspect conversion and stock. Both directories pause the simulation while open.

Follow Marta from the woodcutter to the sawmill and on to a site. Drag to pan, scroll to zoom, click Marta or press F to follow, and press Home to centre. Space pauses. The speed button shows the current speed and toggles 1× and 3×. Use Tab or the arrow keys to navigate and Enter to activate a focused control.

Escape in the valley opens Settings. Close the panel to return to the same speed and pause state. Reverse scroll and the opening tip are saved on this device. **New valley** and **Quit game** require confirmation during play. Valley progress lasts for the session.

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

- [Economy](Simulation/Economy.cs) runs at 60 ticks per simulated second with no Godot dependency. The game and [headless tests](Tests/Program.cs) compile the same code. A single worker handles one item at a time. See [the current recipe and proposed alternatives](game-design.md#two-sets-of-numbers).
- [Valley](Valley.cs) runs the simulation, camera and picking. [Landscape](Landscape.cs) samples the same height function for terrain and feet. [Porter](Porter.cs) selects the illustrated walking sequence from travel direction and carried goods. [Hud](Hud.cs) reads real orders. The Godot test driver is excluded from the game.
- [Anno 1800's cart design](https://www.anno-union.com/devblog-pushing-carts/) makes a journey explain supply constraints. Here a player can cut supply and follow a stranded order. [Foundation](https://store.steampowered.com/app/690830/Foundation/) lets players guide development through areas and roads. Here the player chooses demand while the worker chooses a task. Free placement, road planning and worn paths still belong to future work.
- The [engineering direction](game-design.md#engineering-direction) explains why the game changed after [the retired study](prototype.md).

## Settlement interface

The [Settlers menus](https://settlers.jakelee.co.uk/en/in_menu/menu.htm) separate building and goods overviews. [Warcraft III’s command card](https://classic.battle.net/war3/basics/specialcommands.shtml) changes commands with the selected type. Here, one panel pairs a location portrait with its actual state and actions. Selecting a location never orders work.

[Overview.cs](Overview.cs) registers the locations and goods. The full directories scroll independently of the map. The two bakeries, woodcutter and mill share one selection panel. Goods report logs and planks separately. An item in Marta’s hands is unavailable at the mill. Any new recipe or construction type needs real simulation support before its controls are added.

## Art inputs

The [approved Nordic references](art-direction.md#reference-order) guide future work. They live under `art/`, which Godot ignores. The captures below show the first playable Nordic pass.

The current game loads original generated assets from `ArtWork/`. The new illustrations were generated from the approved references. Vista and Logo are independent layers under native controls in [Menu.cs](Menu.cs). Nordic is a transparent sheet for the shed, mill, bakery, frame, birch and spruce. [Landscape.cs](Landscape.cs) defines the six source rectangles, ground pivots and world scales. The legacy Valley sheet is unused. Yard uses 2 × 2 cells of 627 px for the vacant site, masonry, stores and riverbank. Grass is a repeatable meadow material. Godot imports the saved PNGs directly. Tree placement uses seed 391. No reference image is displayed by the game. MartaToward and MartaAway are original illustrated three-quarter views generated from the same character design using the village art as reference. Each transparent atlas has four 362 px walking frames per row. Rows show empty hands, a round log and a flat plank. The porter mirrors each view for westbound travel. Horizontal ground movement controls facing, so a change in elevation cannot flip the view. Frame-specific boot anchors hold the sprite on the path. Mirrored toward and away poses approximate the projected bearings. The current paths mostly run northwest and southeast. The illustrated smoke, waterwheel and painted stock are static scenery. Trust the counters, carried goods and building stages for live state.

## Directional porter verification

[Settlement](captures/Settlement.png) · [Neighbourhood](captures/Neighbourhood.png) · [Outbound](captures/Outbound.png) · [Before the bend](captures/Pickup.png) · [After the bend](captures/Follow.png) · [Plank](captures/Plank.png) · [Foundation](captures/Foundation.png) · [Completed bakery](captures/Bakery.png)

[Title](captures/Title.png) · [Settings](captures/Settings.png) · [First delivery](captures/Tip.png) · [Valley settings](captures/Options.png) · [Other route](captures/Gate.png)

[Buildings](captures/Buildings.png) · [Goods](captures/Goods.png) · [Mill](captures/Mill.png)

On 19 December 2026 the locally signed macOS release passed 56 checks including capture writes on an Intel Mac with Iris Plus 640. Run the bundled executable with the absolute path of Tests/Play.gd after --script, DOTNET_ROOT unset and PATH limited to /usr/bin and /bin. Set HILLS_CAPTURES to an existing directory. Check for zero failures in the output.

The test covers title navigation, preferences, pause and confirmation, both delivery paths, inspection, stock, suspension, reset, projected axes, dragging and worker picking. It duplicates 18 UI rows in each directory to check scrolling without adding economic state. A 90-frame zoom sample at 1152 × 648 measured 8.71 ms median, 12.26 ms p95 and 26.31 ms maximum. This one-worker check leaves large populations, close roof crossings, small displays, Apple Silicon and Windows unverified.
