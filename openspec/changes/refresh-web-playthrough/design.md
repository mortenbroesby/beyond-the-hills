## Design

Keep tests outside the player. Share startup readiness and current title hit points between the two Node scripts. Use the existing canvas ready signal, visible control checks and screenshots. Follow the actual game screens with real mouse or emulated touch and preserve meaningful assertions. No runtime, asset, UI, CI or publishing edits. Decisions 27 and 28 remain unchanged.

## Risks

Scene artwork is animated and captures can differ despite no navigation. Use bounded waits for observable state. Inspect failures, verify loading and new-game paths, retain console errors and avoid weakening checks to accept blank captures.
