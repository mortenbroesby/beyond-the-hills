## Delivery
- [x] 1. Record owner choice and generate a repeatable original sheet.
- [x] 2. Use shared control and well finishes with distinct active and disabled states.
- [x] 3. Verify both packaged orientations and compare actual player captures.
- [ ] 4. Check the revised Play, primary actions, stationary held state and loading version.
- [x] 5. Check quieter project faces, touch scrolling and preview selection.
- [x] 6. Check the amber and slate palette with the integrated village school and locked projects.
- [x] 7. Check Village Knowledge, type and artwork on a larger screen and both phone orientations.

## Evidence
Two runs of `uv run Tools/carve-controls.py` produced identical images. Built with `ValleyBuild.Mac` and ran `-valleyProof` at 1920×1080, 390×844 and 844×390 after integrating the new study timer. All passed, including scrolling, reopening, locked projects, preview selection, same-build restore and foreign-build rejection. Compare [study details](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Knowledge.png), [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/KnowledgePhone.png) and the [last Build rows](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BuildEnd.png). Check held Play, release outside and loader versions on the automatic web release and record the result in [PR 58](https://github.com/mortenbroesby/beyond-the-hills/pull/58). Physical phone and owner art acceptance remain open.
