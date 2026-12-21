# Author a valley

Copy the last object in [valleys.json](valleys.json), append it with a unique ID and name, then edit its fields. Leave Meadow first. The list order controls the picker and decoration seeds. Each page holds three cards. Keep the text short enough for phone portrait.

| Field | Meaning |
| --- | --- |
| `id`, `name` | A PascalCase identifier and the name players see |
| `benefit`, `cost` | Two lines on the preview card. Check them against the starting stock. |
| `relief` | Plain gives open fields, Terraces uses pine shelves, Highland lifts the hall and favours birches. |
| `coast` | Northern sea edge at x = 0, or null for inland. The shoreline varies up to six cells on either side. |
| `crossing`, `straight` | Suggested bridge [x, z] relative to the hall at [0, 0], and distance north and south before bends start |
| `bend` | Two pairs of amplitude in cells and frequency in radians per row. The rounded sum of the two sine waves offsets the river. |
| `spacing` | Relaxed workshops favour this many cells plus one between centres. Five favours three open cells and four favours two. The mayor favours two open cells for windmills and one for bakeries to shorten supply trips. Closer sites remain legal. |
| `logs`, `stone` | Additional starting goods. Keep the total within camp capacity. |

For example, Willow Inlet combines Plain with a coast at −27. The first crossing sits four cells north of River Meadow’s. Try moving the coast to −32 on a copy. Walk north to (0, −31) to test the new shore.

Run from the repository root with Python 3 and .NET 8.

```sh
python3 Tools/valleys.py
python3 Tools/valleys.py --check
dotnet run --project Tests -c Release
```

Commit the JSON and [generated catalog](../Assets/Simulation/Valleys.g.cs) together. The game reads the compiled definitions. There is no runtime JSON loader or save migration. Rebuild before testing changes.

The generator checks field ranges. The simulation suite checks actual openings, bridge access, landmarks, fishing and production. Keep shared seed patches, landmarks and the hall clear of water. Check both roles and the preview in the [player](../README.md#build-and-check) before accepting a new valley. The presets support one river and an optional northern shore. New relief algorithms, additional rivers and hand-painted tiles need separate design work.
