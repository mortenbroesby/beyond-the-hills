- [x] 1. Check moving tool contact in the existing worker journey.
- [x] 2. Separate hammer contact and recoil from the braced saw stroke.
- [x] 3. Inspect carry, build and framing in packaged views, verify controls and record limits.
- [ ] 4. Owner timing review.
- [x] 5. Remove permanent woodcutter logs and verify empty, stocked and emptied views.
- [x] 6. Isolate the road input at frame 349 and exercise the full route check.
- [x] 7. Align the sawmill decks and stock and rerun the workshop checks.
- [x] 8. Verify moving log contact with the skinned resident at eight bearings.
- [x] 9. Check both Back destinations in the existing village and roads replay.

## Mac verification

- The unmodified stroke failed the new worker-motion check. At the end of the push the near edge was only 0.09 units from the palm. The fixed-length saw now leaves 0.114 to the edge. The hammer contacts the peg for about 0.108 seconds before recoil. No equipment mesh, job timer, stock or character model changed.
- Built with ValleyBuild.ProofMac. Reviewed the 640×480 sequence at 24 fps from carry through lift, contact, rebound and sawing. On 51f30c26 including #466 and #467, worker-motion and trade-shift passed at 1280×720 and 390×844, plus saw-feed, greetings, crew and recovery at 1280×720. The recovery check rejected a foreign build and restored a current save.
- EmptyLodge, StockedLodge and CollectedLodge show zero, one and zero stored logs at the same camera angle. Only the axe and chopping block remain when empty. SawLog and CutBoards follow the actual delivery into production. The unchanged foundation check passed all four bearings and sizes 2.4, 7.5, 16 and 24. Marta carried timber through eight checked bearings.
- Rotated views include intermediate angles in portrait. Posts and trees can hide the work from behind. This pass does not introduce camera cutaways or articulated finger simulation. Web and physical devices were not tested for this revision.
- Full ProofMac at 8eade7d8 passed the timber grip, both Back destinations and rejection of the second workshop route. It stopped later at frame 364 with "Climb omitted" in CheckExplorationAndLessons after starting a separate Meadow settlement. The terrain and route-time rules and that assertion are untouched. Full replay beyond frame 364 remains unverified. Next investigation is whether the current map still has a legal uphill road from (6,1) to (1,1).
