## 1. Player interfaces

- [x] 1.1 Fit the Field kit and inspect anchored movement and actions.
- [x] 1.2 Fit the illustrated pack and verify end-to-end scroll, selection and actions.
- [x] 1.3 Show live sawmill information and check its controls.
- [x] 1.4 Illustrate the arrival and verify mail choices.
- [x] 1.5 Inspect player evidence at phone and desktop sizes and run strict checks.

## Verification

With River Meadow #530 integrated, the packaged Mac player passed dock, kit-ui and mail at 390×844, 844×390 and 1280×720. The role-tab and targets scenarios also passed at 390×844. Reviewed idle, drag and release frames in both phone orientations, the founded contextual controls, the compact solo controls, Signe’s arrival, a working sawmill and the pack at both ends. The pack proof exercises wheel and thumb scrolling and selects slot 24. No simulation changes.

Ran python3 Tools/check-openspec.py origin/main and openspec validate --all --strict. Physical touch and WebGL remain untested in this pass. Owner review of the fitted controls in motion remains open.

## 2. Phone joins

- [x] 2.1 Align the clock and navigation, fit the smaller Village and Runa faces and preserve role gestures.
- [x] 2.2 Ease the joystick shoulder into the Field kit and inspect packaged portrait, landscape and desktop views.

## 3. Focused controls

- [x] 3.1 Match focus feedback to both role faces and shared screen and satin actions.
- [x] 3.2 Inspect focus transfer in packaged views and verify unchanged gestures and commands.

### Phone trim and focus evidence

The previous generic focus rectangle failed the packaged role-tab check at 390×844. With the new treatment, ValleyBuild.ProofMac passed role-tab, dock and satin-menu at 390×844, 844×390 and 1280×720. The Runa and Village switch retains its 144×44 target, rejects vertical drags and accepts taps and horizontal swipes. ClockFocus shows focus leaving the switch. FoundedRest, FoundedDrag and FoundedRelease retain one stationary surround. The compact solo dock and separated wide layout retain their edge anchors. Focus on Settings Back uses an inset mark. Final polish moves the focus stroke inward at the right edge and clears the dialog shadow.

Run python3 Tools/check-openspec.py origin/main and openspec validate --all --strict. Physical touch, WebGL and owner acceptance remain unverified for this pass.

## 4. The two paths

- [x] 4.1 Fit the solo portrait kit and check movement, nearby actions and the transition after founding.
- [x] 4.2 Illustrate camp, sleeping, cart and both planning choices with the existing controls.
- [x] 4.3 Inspect packaged portrait, landscape and desktop journeys, cancellation and planner outcomes.

ValleyBuild.ProofMac passed quick-village and dock at 390×844, 844×390 and 1280×720. Reviewed the illustrated planner choices, camp and cart previews, and portrait steering at rest, drag and release before and after founding. The boot stays in its panel and Work appears after founding. Physical touch, WebGL and owner visual acceptance remain open.

## 5. Letters and conversations

- [x] 5.1 Unify arriving mail and signed letters while keeping the journal and explicit actions.
- [x] 5.2 Fit painted speakers to the dialogue and give nearby prompts the appropriate art.
- [x] 5.3 Inspect packaged mail, inn and Field kit journeys in portrait, short landscape and desktop.
- [x] 5.4 Match the sealed arrival and verify both responses with river-opening.

ValleyBuild.ProofMac passed mail, after-work and dock at 390×844, 844×390 and 1280×720. The integrated portrait run also passed river-opening, including Later, Break the seal, skipping and restoring. Inspected [player captures](../../../art-direction.md) for the sender, the inn, the campfire and the lower-left stick. Reading leaves the request unaccepted. Physical touch, WebGL and owner acceptance remain open.

## 6. Pack, Craft and trading post

- [x] 6.1 Illustrate pack ownership, available food and occupancy without moving the scrolling grid.
- [x] 6.2 Group Craft recipes and pair the selected tool with its purpose and current cost.
- [x] 6.3 Align the merchant’s goods, prices and feedback while preserving other tabs and roles.
- [x] 6.4 Verify browsing and Back, inventory and public trade on packaged portrait, landscape and desktop layouts.
- [x] 6.5 Retire the old tool sheet and runtime gemstone drawings, check painted tools, minerals, ingots and gems in the player.
- [x] 6.6 Match close and disabled outlines and check the Web preview settings and detail keys.

ValleyBuild.ProofMac on f629dac7 passed kit-ui, offers, copper and gem-mine at 390×844, 844×390 and 1280×720. Reviewed [pack and recipe art, ore stock and a sale](../../../art-direction.md) including scrolling, cost and balance checks, narrow Back, the desktop recipe split, tool upgrades and the last quartz sold. The 1254×1254 PackTools and 2172×724 StorageOre sources each have a WebGL 512 override and matching Illustration key. Physical touch, actual browser streaming and owner visual acceptance remain open.

## 7. Action and material consistency
- [x] 7.1 Replace misleading camp, gathering, study and panel symbols with painted subjects.
- [x] 7.2 Share land command pictures and material art across menus.
- [x] 7.3 Inspect packaged portrait, landscape and desktop layouts and check Web texture imports.
- [x] 7.4 Match tutorial, activity and destination cues with the actions they describe. Expose existing lesson and restore checks as a focused packaged scenario.
- [x] 7.5 Remove the empty header row observed in VillageLesson and recheck the lesson on all three layouts.

ValleyBuild.ProofMac on eac1f4f7 passed lessons, actions, dock and kit-ui at 390×844, 844×390 and 1280×720. Portrait also passed boulders, studies, work-menu and first-gathering. [Player views](../../../art-direction.md) show that choosing Gather and inspecting a rock leave work unstarted. Cancel preserved the rock and resuming flint work yielded two stone. The fishing lesson resumed after save and dismissal preserved the cast. The village lesson now follows the day bar at y=72 on the portrait fixture. The care strip uses the same anchor and reserves its height when present. Its simultaneous display with the lesson was checked in code only.

In dock, SoloRest, SoloDrag, SoloRelease and their Founded counterparts kept the base against the lower-left safe edge on both phone layouts. The desktop mouse layout uses the lower command row. The 1254×1254 FieldActions sheet has a 512 WebGL override and matching Illustration key. Browser streaming, physical touch and device rotation remain untested. After #557 the decoration groups use text choices while the land drawer uses painted tools.

## Touch follow-up
- [x] Reproduce Cook and slot badges on the phone HUD.
- [x] Align pressed treatment and suppress touch keyboard hints.
- [x] Verify portrait, short landscape and desktop with the packaged player.

ValleyBuild.ProofMac touch-kit found the shortcut 6 beside a real four-stone stack on both phone layouts. The old focus stroke crossed Cook in portrait. The same check passed after the change at 390 × 844, 844 × 390 and 1280 × 720. The panel picker checked the middle and both sides of Cook, then the proof sent down and up events at its centre with the HUD pointer at that location. Recipes opened without starting a task. Meadow also passed. Physical phone, Safari, WebGL and hardware number key input remain untested.

| Layout | Cook | Pack |
| --- | --- | --- |
| phone | [Before](../../../captures/TouchKit/phoneHeldBefore.jpg) · [After](../../../captures/TouchKit/phoneHeldAfter.jpg) | [Before](../../../captures/TouchKit/phonePackBefore.jpg) · [After](../../../captures/TouchKit/phonePackAfter.jpg) |
| wide | [Before](../../../captures/TouchKit/wideHeldBefore.jpg) · [After](../../../captures/TouchKit/wideHeldAfter.jpg) | [Before](../../../captures/TouchKit/widePackBefore.jpg) · [After](../../../captures/TouchKit/widePackAfter.jpg) |
| desk | [Before](../../../captures/TouchKit/deskHeldBefore.jpg) · [After](../../../captures/TouchKit/deskHeldAfter.jpg) | [Before](../../../captures/TouchKit/deskPackBefore.jpg) · [After](../../../captures/TouchKit/deskPackAfter.jpg) |
