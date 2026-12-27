## 1. Detail
- [x] 1.1 Improve face contours, features, hair and workwear using the original rig.
- [x] 1.2 Raise workshop and house profiles and refine materials and trim.
- [x] 1.3 Check the web resolution budget, two viewport shapes, all headings and loaded poses.
- [ ] 1.4 Owner visual review.
- [x] 1.5 Check adult proportions and silhouettes against the resident study.

## Evidence

- Decisions 08, 11, 12, 24, 26 and 27. The first detailed model still had a broad silhouette and a large head. Compare [all eight rigs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageCast.jpg), [full-body portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentPortrait.png) and [walking with and without a log](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentHeadings.gif) against the [resident study](../../../art/references/3d/resident-and-screens.png). The lineup is staged at a shared zoom of 0.985. The turning sequence uses 0.85.
- Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyProof` at 1280 × 720 and 390 × 844. Both reached `VALLEY PASS`. Marta uses 5,366 vertices. The player checks all eight meshes, loaded grip, eight headings, 32 boot poses, wall clearance, four workshop bearings, both mill drives and checkpoint isolation. The Mac portrait run is a resized window.
- New building proportions raise the roof and eaves together. [Compare the mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillBearings.gif) and [cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FinishedCottage.png). The doors, foundations, water level and occupied parcels are unchanged.
- The [web template](../../../Assets/WebGLTemplates/Valley/index.html) permits up to 2.25× pixel density. The initial viewport limits supersampling to about 2.4 million pixels, with a floor of native CSS resolution. Physical phone performance and owner review are still open. Check the sense of scale between people and their doorways.
- `ValleyBuild.Web` succeeded. Chrome touch emulation with device pixel ratio 3 gave a canvas of 878 × 1899 at 390 × 844. Entered as Marta, dismissed guidance and switched to Village. At 980 × 642 both Foot treadle and Waterwheel appeared on valid sites. Confirmed the riverside order, observed Marta bringing a plank and checked the [completed mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RiverWorkshopWeb.jpg). The preview build showed v1.0 during portrait and landscape loading, on the title and in Settings. No Safari or physical-device test.

## Three-valley integration

Merged the map selector and terrain from ff4660d. The slope warning takes priority over the mill label. On level sites the site determines the mechanism and leaves production unchanged. Proof frames 350–351 check the mill and cast before terrain frames 359–365. All 27 simulation groups passed with `dotnet run --project Tests -c Release`, including independent bread production in all three valleys.
