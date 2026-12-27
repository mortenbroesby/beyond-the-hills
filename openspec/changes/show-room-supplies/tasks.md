- [x] 1.1 Show stored logs, planks, grain, flour, bread and biscuits inside their workplaces.
- [x] 1.2 Verify count transitions, mixed batches, suspension, room changes and picking on both phone layouts.
- [x] 1.3 Record captures, validate OpenSpec and run simulation and player checks.

## Evidence

- Release simulation passed 70 groups. Strict validation passed 89 OpenSpec items and cumulative coverage passed.
- Mac Unity `-valleyScenario room-supplies` passed at 390×844 and 844×390. Real handoffs covered [18 logs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/FullRack.png), emptying the shed, [mill output](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/MillBoards.png), baking and [pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/CoolingLoaf.png). Fixtures covered suspended mixed ingredients, two flour sacks, a farm sheaf and biscuits. Each check compared visible meshes and station bounds.
- `-valleyScenario interiors` passed all four bearings on both layouts. Physical phone legibility remains open.
