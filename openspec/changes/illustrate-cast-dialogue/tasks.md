## Illustrated speakers

- [x] 1.1 Make and inspect the twenty original paintings against the cast.
- [x] 1.2 Route conversations, letters and story quests through illustrated portraits. Preserve model views and verify every name and slot.
- [x] 1.3 Check actual player captures, web asset routing and document the art map.

## Evidence

- Reviewed all twenty illustrations against the fitted cast and earlier inn style. Five four-person sheets share a consistent crop. The 64 named variants map to their template, including synthetic arrivals beyond slot 32. Edda has her own painting.
- Before implementation the lantern proof failed when dialogue showed the fitted sheet. Afterward ValleyBuild.ProofMac on Unity 6000.3.31f1 passed lantern, mail and dock at 480 × 852, 852 × 393 and 1280 × 800. Also passed childhood, friends, millstory, neighbour-help and crowd at 480 × 852.
- Inspected both speakers, the personal and village letters, scrolling, the mill and request portraits, the neighbour book and fitted People rows. Updated the requests proof to check equal button widths, separation and aligned edges after its old width calculation blocked the speaker check. The joystick stayed anchored at rest, through a drag and after release before and after founding.
- Verified all five WebGL preview overrides and deferred keys. Ran node --check Tools/opening-web.cjs and python3 Tools/test-web-assets.py. Physical devices and a built WebGL session were not tested locally.
