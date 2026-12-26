## Context

The current fire scales rigid meshes. The camp has four viewing directions and workshop mouths have fixed openings.

## Goals / Non-Goals

Keep a clear silhouette at play scale with detail up close. Leave beacons and work timing alone.

## Decisions

Share a small procedural transparent surface and the world animation clock. Face open fires toward the camera and fix enclosed flames to the oven. Anchor the bright core to fuel, vary tongues independently and fade escaping sparks. Use the existing lit state to gate all light.

## Risks / Trade-offs

Transparency needs depth testing against stone and people. Check rotation, daylight and night. Keep fragment work local to hearths and check stopped motion.
