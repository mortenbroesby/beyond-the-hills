## Order

- [x] 1. Reproduce the parser failure on c91d0b10 with the pinned Editor.
- [x] 2. Repair empty slot serialization and inspect the layers loaded by Unity.
- [x] 3. Repeat startup without the probe and verify Mac recovery.

## Evidence

On c91d0b10 the following command logged a TagManager parser failure at line 41 despite a successful exit. U points to the pinned 6000.3.31f1 Editor executable.

```sh
Tools/unity-batch.sh "$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget OSXUniversal -logFile /tmp/valley-startup.log
```

Changed only the 27 bare list entries to explicit empty strings. A temporary Editor check read all 32 serialized slots and compared LayerMask.LayerToName for every index to the expected mapping. It found zero custom tags, a single Default sorting layer with ID 0 and a single Default rendering layer. Removed the check and its metadata. Repeated the command and built ValleyBuild.ProofMac. Both logs were free of parser failures and the packaged recovery scenario passed at 1280×720. Verified on Intel macOS with the existing Library. No separate mobile or Web run.
