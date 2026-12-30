## Why

Release queue runs 52777991415 and 52779497723 failed at 80,116,710 and 80,901,202 startup bytes. The owner requested temporary headroom pending consolidation.

## What Changes

Raise the shared WebGL startup allowance from 80,000,000 to 200,000,000 bytes. Keep the existing size estimate, publication checks and asset handling.

## Impact

Delivery tooling and documentation only. Larger downloads may take longer on phones. Reassess the ceiling using measured startup size in the later consolidation session.
