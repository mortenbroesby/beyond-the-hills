## Delivery
- [x] 1. Check seed switching and repeat previews in the player.
- [x] 2. Integrate with free play and direct work without changing simulation costs.
- [x] 3. Check both orientations, update examples and record limits.
- [x] 4. Verify each ongoing focus, physical deliveries, interruption, restore and direct harvest.

## Verification
All 56 simulation groups passed with `dotnet run --project Tests -c Release`. Packaged Mac proofs passed at 390×844 and 844×390, including current save restore and foreign build rejection. See [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/WorkFocus.png), [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/WorkFocusWide.png), [next bed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldNext.png) and [ripe crop](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldRipe.png). Physical iPhone and live WebGL play remain unverified for this change.
