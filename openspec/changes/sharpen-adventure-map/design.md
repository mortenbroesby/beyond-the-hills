## Approach

Separate the world grid from the drawing resolution. Sample across the same half-cell extents as the existing marker projection. Smooth the exploration edge, keep water, bridges and roads tied to surveyed cells and keep unexplored relief decorative. Preserve the dark teal, green and gold palette.

Reuse the chart texture while open. Bound the raster dimensions and render only on first use, resolution change or map or discovery revision. Write directly to texture storage. Retain scene cleanup and separate moving markers.

## Verification

Compare the same packaged rivercraft views before and after at 1280×720, 390×844 and 844×390. Inspect the active scout, surrounding interface and personal controls. Avoid permanent trial code.

## Owner amendment after the first trial

Replace north-up projection with the camera's ground axes. Keep all 69×69 cells visible as an isometric diamond. Use the same basis for terrain and markers. Move the dungeon button into a dedicated row to keep hit areas clear and rotate the compass with the terrain.

The CPU trial took roughly 289–899 ms per 632×366 redraw on the busy Intel Mac. Replace per-pixel managed work with one cached GPU pass from a small grid of surveyed data. Reproject when the bearing changes. Verify orientation, coverage, hit separation, cleanup and the existing dungeon journey. The trial is local evidence only.

The 1280×720 return capture showed the river notice overlapping the header after the panel grew. Constrain wide-layout notices to the space beside the chart. Retain the existing top notice above the panel in tall portrait.

A 1366×1152 capture also showed a header overlap in the narrow HUD layout. Use available chart space independently of the HUD breakpoint. In short, narrow windows use the existing reward area for transient messages.

## Bound maps · decisions 3, 4 and 27

I can match a numbered place to the parchment key and choose Walk as Runa or View as the village. Share the folded map artwork, dark binding, brass trim and satin buttons across both charts. Keep the 328 by 192 terrain, compass and fog, with a fixed action below the adventure map for the dungeon. Keep scout choices and notices clear in short and tall layouts.

Register the adventure frame as a world input exclusion zone, including gaps and disabled controls.
