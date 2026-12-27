---
name: game-ui-review
description: Use for every Beyond the Hills UI change. Check for floating UI across gameplay, HUD, onboarding, menus and touch controls. Use for icon choices, crowded screens, player journeys, navigation and interaction reviews. Excludes purely decorative art and simulation balancing.
---

# Game UI review

Start with a player trying to do something. Write the expected result in their words. For an unfamiliar player, cover the labels in your notes and try to predict the consequence from the screen alone. Then check the actual handler. Never claim a player understood a control on the strength of a screenshot.

## Check for floating UI on every UI change

**Block acceptance if any control floats.** Inspect the whole affected screen, including unchanged neighbours. Every persistent control needs a clear visual anchor to a safe screen edge, a visible group or its target. Fixed coordinates and passing overlap tests alone are insufficient.

- Compare rendered phone portrait, short landscape and desktop views. Check what happens when nearby bars, prompts or panels appear, move or disappear. Look for unexplained gaps, detached controls and jumps after rotation or a role change.
- On mobile, show the joystick in the capture. Its base must stay anchored at the lower-left safe edge or directly above a visible control row, with only the intended spacing. Only the thumb knob should move during a drag. Check idle, drag and release before and after founding. Reject the [empty gap left below the joystick](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Arrival.png) when energy moved under the clock.
- Report the anchor, viewport, state and capture for each affected layout. Fix and recheck floating controls before marking the UI ready. Identify untested layouts explicitly.

## Follow the decision

- Record the build, role, input, viewport, save state and entry route. Start a fresh River Meadow journey before using development fixtures. Try continuing as Runa indefinitely as well as founding early. Consult the current design decisions and repository instructions before changing code.
- For a full audit enumerate Panel in Assets/Play/ValleyGame.cs, TrailPage, InnPage and overlays controlled by flags. Follow the open, submit and Back handlers. Confirm each capture belongs to the same entry route before treating a sequence as a journey. Separate publicly reachable UI, conditional UI, developer shortcuts and unreachable remnants. Check loading and returning to a save separately.
- For each decision record **goal → visible clue → expected effect → actual effect → way back**. Count intentional presses from the same starting state. Include empty, unavailable, interrupted and already-completed states. Flag the first misleading choice, even when the final screen looks good.

## Give each control a home

| Player question | Place | Example |
|---|---|---|
| What matters while moving? | HUD, only while useful | Energy, a live threat, progress and cancel |
| What can I do here? | World or contextual action | Cook beside a fire, inspect a tree, guard a strike |
| What could I work towards? | Journal | A supper request, a challenge, progress and a named destination |
| What does the village own or need? | Overview and drill-down | Goods totals, availability, delivery or shortage |
| How do I change how I play? | Settings or camera controls | Sound, motion, rotate and return |

Keep mission acceptance, travel and delivery distinct. Let a nearby person offer conversation without requiring a journal detour. Keep reflex actions, stop and cancel directly available. Nest related, infrequent choices behind a meaningful parent. If the parent only means “miscellaneous”, try grouping by the player's verb. Reject a deeper path when it adds repeated taps without improving prediction.

## Make the first tap safe

Use a familiar silhouette in a stable slot for frequent, reversible navigation. Give it a programmatic name and pressed or focused feedback. A new symbol should open a named, reversible view or have a visible cue. Check the icon at actual size, with colour removed, without hover and again after a return visit. A name in a test selector alone does not establish assistive technology support.

Compare object and command icons with their neighbours in the rendered screen. Match the painted Toolbar and FjordActions art in silhouette weight, lighting, detail and apparent size. Replace outliers wherever that action repeats, including headings and alternate role menus. Keep simple navigation and playback symbols legible.

Use a verb when meaning is ambiguous. “Walk to Signe” and “Talk to Signe” predict different results. Put a short consequence beside choices that look similar. Show material, quantity, ownership and permanence before a spend. Check the value on a disabled button against the condition disabling it. Contrast a missing bakery with a working bakery holding zero bread. Show why an expected action is blocked and where to recover. Hide irrelevant options. Preserve explicit consent for cutting, spending, fighting and founding.

## Verify and report

Run the route from the public start with hints off, then with mouse and touch-sized layouts including portrait, short landscape and desktop. Inspect actual rendered text, target bounds after scaling, safe areas, occlusion, contrast against moving scenery, focus order and Back at each depth. Try a mis-tap, repeat input, movement, cancellation, reload and a role change. Check that the world did not also receive the press. Compare a repeat player's path with the beginner path.

Report evidence by surface and severity. Prioritise unintended irreversible effects and blocked progress, then misleading or hard-to-find controls, then cosmetic improvements. Include an exact reproduction, proposed change, what stays fast, a falsifiable acceptance check and untested inputs. Separate observed results from hypotheses. Use [the research notes](references/patterns.md) for precedents and measurement limits. Treat the [dated review](../../../interface-review.md) as a baseline to recheck.
