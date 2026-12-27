## Why

Unity 6000.3.31f1 reports a TagManager parser failure at line 41 even when batch startup returns success.

## What Changes

Repair the serialization of unused layer slots without changing the project's tags, indices, sorting or rendering layers.

## Impact

Project settings only. No gameplay or design decision changes. Decisions 27 and 30 retain controls and opening behaviour.
