## Approach

Compare identical seeds and complete day digests in Release. Use operation counts or isolated timings to identify repeated work. Prefer local reuse within one generation, tick or frame. Any longer reuse must account for mutation and replacement and have a regression check. Keep ordering, randomness, time steps and validation intact.

Measure packaged Building Rush separately with the same settings on each revision. Separate world startup and CPU refresh from frame intervals. Reject changes that trade visible fidelity or freshness for speed. Revert each independent optimization if the target cost fails to improve reproducibly.
