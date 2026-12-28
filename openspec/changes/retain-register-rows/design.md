## Decisions

Keep the illustrated Register and current input handler. Use stable row slots within the visible range and at most one extra row. Do not retain worker identities or simulation data across draws. Keep visual anchors and hit testing unchanged.

## Risks and verification

Exercise scrolling, filter changes and Back without changing input ownership. Inspect matched portrait, landscape and desktop captures including the return to world controls.
