## R2 · Implementation review

- [x] 1. Characterise axe, hammer and pickaxe costs, camp restrictions, protected timber, mixed payment, stale quotes and full packs in simulation tests.
- [x] 2. Share a calculation between preview and craft. Verify a cancelled or invalid attempt has no effects and one confirmation creates exactly one tool.
- [x] 3. Connect Pack to list and detail views with clear sources, missing quantities, destination, result and Back. Retain all forge functions and update guidance.
- [ ] 4. Check handoff, same-build recovery, foreign-build rejection and private storage isolation. Replay hints-off harvesting, crafting and a mine trip using taps and mouse.
- [ ] 5. Attach phone and desktop captures, PR and playable build. Ask the owner to predict the debit before crafting and locate the resulting tool.

## Evidence for [PR #21](https://github.com/mortenbroesby/beyond-the-hills/pull/21)

`dotnet run --project Tests -c Release` passed 35 groups. Check the pickaxe with one packed plank and one hall stone. Reusing an old quote or attempting a purchase that needs protected planks leaves both inventories untouched.

[Desktop recipes](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Recipes.png) · [Phone cost](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PickaxeRecipe.png) · [Metalwork](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Forge.png)

Unity 6000.3.31f1 macOS `-valleyProof` passed at 1280×720 and 390×844 including mining, upgrades, role changes, restore, foreign-build rejection and a mixed payment while a private iron axe remained stored. Chrome mouse and touch emulation crafted a pickaxe into slot 2, checked the next blocked recipe and stored the tool. A full browser trip into the mine, physical phone and owner review remain open.
