## Opening
- [x] 1. Match the four paintings to Runa with a blue night cape and preserve the valley transition.
- [x] 2. Integrate the progress treatment and retain retry, music and version behaviour.
- [x] 3. Check actual loading and title views in both orientations, validate and record evidence.

## Evidence

- [Phone night](../../../captures/Aurora/Night390.jpg) and [day](../../../captures/Aurora/Day390.jpg), [wide night](../../../captures/Aurora/Night844.jpg) and [day](../../../captures/Aurora/Day844.jpg). Runa’s braid and boots remain visible above the actions. No gameplay controls or joystick on the opening.
- Mac ProofMac `interface-motion` passed at 390×844, 844×390 and 1280×800. Chrome exercised the template with a controlled progress callback at those sizes plus 320×568 and 768×1024, with reduced motion and a simulated failure at 568×320.
- `python3 -B Tools/test-web-assets.py --browser` passed including music and cache behaviour. Full WebGL and physical phone acceptance remain unverified.

- [x] 4. Reduce Runa’s scale and cape movement and retain the previous daylight palette remove the handheld lamp by day and check the new pairs.
  The final painted figure occupies about 18% of the portrait and 31% of the landscape source height. This is a smaller reduction than the initial design estimate. The muted study was discarded.
