# Beyond the Hills | Nordic art direction and UI

Use this handoff with the current checkout of mortenbroesby/beyond-the-hills. Read AGENTS.md, the game manual and current controls first. This updates the visual direction. Preserve the economics, controls and 30 gameplay decisions. Check current work before editing. The original scripted delivery study is historical.

## Reference priority

1. **01 Green Troll Menu** defines the selected title treatment. Keep the sleeping moss-haired troll resting on the green wordmark, leaf details and forest green Play button. The logo is embedded in the menu concept. The earlier red berry and orange sun versions are retired. Keep the illustrated vista, but use the wardrobe in 03 for villagers.
2. **02 Isometric Settlement** is the primary gameplay reference. Prioritise camera geometry, footprint alignment, scale, legible deliveries and the green HUD. The artwork is an aesthetic target. Derive geometry from the camera.
3. **03 Valley Folk** guides clothes, silhouettes and personality. Adapt details for small sprites or meshes.
4. **04 Settings Layout** and **05 First Delivery Layout** are supporting sketches only. Replace orange highlights with forest green and use the camera from 02. Do not copy their older perspective or assume every depicted setting exists.

Use original reusable assets and native interactive UI. Never bake an entire mockup into the playable world or use a screenshot as a clickable menu. Keep the asset workflow reproducible and minimise manual art work for the owner.

## What should it feel like?

Timeless Scandinavian countryside with a little hidden folklore. Red and ochre painted timber, white trim, birch, spruce, water-powered mills, mossy shingles, wildflowers and handcarts. Avoid castle-town medieval styling and conspicuously contemporary machinery. The villagers mix heritage knitwear with familiar practical work clothes. Give Marta a readable braid, knitted cap, patterned sweater, work dungarees and boots. Keep carried goods distinct from clothing. Let a sleeping boulder troll, a nisse peeking out or an unlit carved stone reward close observation. Keep everyday work at the centre.

## Camera and rendering

The menu can use a painterly perspective. Gameplay needs a consistent fixed orthographic view. Test a 45 degree yaw and roughly 35.264 degree downward elevation against the existing Godot camera. These are starting values. Verify that equal ground axes project symmetrically at about 30 degrees to horizontal on flat terrain. Keep the same world units, ground pivots and artwork at all zoom levels. Align modular footprints, roof ridges, timber stacks and construction phases to a hidden grid. Keep paths and water organic. Test tree and roof overlap, sloping ground, foot contact, carried cargo and picking throughout a live trip.

## First interaction

- Title screen with Play, Settings and Quit. Play enters the current playable valley. Offer Continue only if it can resume real state.
- Settings reachable from menu and game. Preserve previous pause state, restore keyboard focus, expose working settings only and persist preferences. Reuse the same theme for controls, hover, pressed, disabled and keyboard focus. Keep strong contrast without relying on colour alone.
- In the valley show stock at upper left, time controls and settings at upper right, a dismissible tip or Marta's activity at lower left and the selected plot at lower right. Selecting a plot inspects it. An explicit priority action changes orders. Explain this accurately in the tip. Use Suspend and Resume for retained materials. Preserve access to logging, follow, centre and reset. Protect progress from accidental reset or quit.
- Keep counters and changing stock driven by real state. Extra buildings and crowds in 02 are a visual ambition. Do not simulate progress with decorative props or expand the economy solely to match a picture.

## Verify the result

Compare against current captures. Prioritise a working menu to valley flow and a geometrically sound playable scene. Test keyboard and mouse, settings return, pause, a priority switch mid-delivery, suspend and resume, and small-window layout. Capture the menu, settings, opening view and a busy delivery at three zoom levels. Report evidence, untested behaviour, placeholders and the largest remaining visual gap. Distinguish reference images from actual game captures.

## Drive references

- [01-Green-Troll-Menu.png](https://drive.google.com/file/d/1joYJoRZnNRf5lwN68QdhsMMIIchFxnNA/view)
- [02-Isometric-Settlement.png](https://drive.google.com/file/d/1KiuDsIYvAPu3znEXVp4s7FexRRFEl_Y4/view)
- [03-Valley-Folk.png](https://drive.google.com/file/d/1J_2JVcw8EjRGO3KsMdZpCkahFoApGuqa/view)
- [04-Settings-Layout.png](https://drive.google.com/file/d/1fmeiXnSv_qZwAdidqqf_zms2KgnqoTP0/view)
- [05-First-Delivery-Layout.png](https://drive.google.com/file/d/1XfozxTGbflftstipNBBX_mucqvzh9P8f/view)
