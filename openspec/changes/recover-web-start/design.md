## Design

Treat loading, failed and ready as separate states. A confirmed failure can start a fresh document once when the page is visible and connected after an interruption. Bound automatic retries in tab storage and allow manual retry even without storage. A progress timeout offers a choice while leaving a slow transfer alive. Ignore late progress after failure. Stop monitoring before gameplay. Use a fresh page to discard the partial runtime and preserve browser storage.

Test the current template against a controlled loader and a real interrupted WebGL data request. Check portrait, landscape, recovery and no reload after successful startup. Physical iOS background suspension requires a device check.
