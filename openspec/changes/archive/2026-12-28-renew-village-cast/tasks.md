## 1. Baseline and first contrasting pair

- [x] 1.1 Inventory all eighteen non-hero slots and review the current player portraits in the population proof. Record the [roster](design.md).
- [x] 1.2 Draw Marta and Erik individually in matching front and side T-poses. Review against existing captures and Runa.
- [x] 1.3 Sculpt and texture both, then fit Runa’s rig and clips. Compare the hands, faces, stance and silhouette against their sheets.
- [x] 1.4 Build a repeatable import for both and measure mesh, texture, animation, memory and player costs before scaling up.
- [x] 1.5 Integrate both and inspect walking, turning, loads, tools and work in the player at desktop and phone sizes.
- [x] 1.6 Verify standing heights against playable Runa and preserve individual variation.
- [x] 1.7 Fit Runa’s three trail packs to her moving back and inspect rear and profile player views.
- [x] 1.8 Check a full walk and run cycle, shoulder attachment, continuity and a stationary pack at rest.
- [x] 1.9 Fit the front strap to the tunic and check the profile through walking, running and bending across pack sizes.

## 2. Complete twelve base prototypes

For each pair preserve the two drawings, editable models and maps, check rig and fit, then integrate and review the player views before marking it complete.

- [x] 2.1 Liv and Nils
- [x] 2.2 Signe and Ida
- [x] 2.3 Oskar and Freja
- [x] 2.4 Astrid and Ingrid
- [x] 2.5 Leif and the merchant

## 3. Complete the remaining identities

- [x] 3.1 Draw, model and verify Alva, Tor and Birk with their own clothing, faces and silhouettes.
- [x] 3.2 Draw, model and verify Rune, Solveig and the surveyor. Check both indoor hosts.
- [x] 3.3 Verify later arrivals, People, work and same-build recovery. Compare crowded performance with the baseline and inspect all bearings at phone and desktop sizes.
- [x] 3.3a Use the same 32-resident fixture and consecutive frame sampler on the playable Runa baseline and the fitted cast. Keep close-ups and turns outside the timed interval.
- [x] 3.4 Retire unused old model resources and generators, validate coverage and record final evidence.

## Baseline

The Mac population proof on the playable Runa branch passed cast bounds, grips and roster checks. Inspected the named Cast images for all 18 non-hero entries. Current clothing relies heavily on the same zigzag yoke and trouser cut. Preserve the recognisable hair, silhouettes and palette cues while varying garment construction.

Reviewed [the two full T-pose sheets](../../../../art/village-cast/README.md) at 1536 × 1024. The shoulder-height hands are visible end-on in both profiles. Use Marta’s front view to resolve the pouch and braid sides.

### First pair evidence

For 1.3, `node Tools/Runa/check-cast.mjs` checked Runa’s hierarchy, motion tracks, weights, Erik’s palm thickness and arch, finger stretch and sole clearance over 32 samples per clip. Both [masters](../../../../art/village-cast/README.md) passed glTF validation without errors or warnings. Reviewed front, profile, back, faces, walking, running and waving in a WebGL viewer. Reshaped Erik’s palms and thumb opposition after the edge-on review. The 390 × 844 check was a model preview. Player scale, tool contact and crowd cost remain open in 1.4–1.5.

### Playable pair

- For 1.4 run both Node checks and the [import](../../../../Tools/Runa/README.md). Two runs matched for all six outputs. The shared motion is 36,000 bytes. Marta uses 9,967 vertices, 17,268 triangles and 263,368 bytes on disk. Erik uses 11,426 vertices, 20,013 triangles and 303,182 bytes. The old meshes used 244,040 and 199,934 bytes. The two 1584 × 2112 atlases total about 10.5 MB as PNGs, up from 8.5 MB. They retain the existing deferred Web delivery.
- For 1.5 and 1.6 the Mac population proof passed at 480 × 852 and 1280 × 800. The vertex and index buffers occupied 980,704 and 1,125,566 bytes. Sampling each walker 512 times took 11.6–16.3 ms per batch. These timings exclude drawing and do not predict frame rate. The measured standing heights were Marta 0.911, Runa 0.972 and Erik 1.008. The crew scenario passed at both sizes and saw-feed passed in portrait.
- Inspected both cast portraits, the village, walks, rear turns, log support, hammer lift and impact. The proof compares Unity’s baked skinned mesh with the CPU mesh and renders the measured pose to avoid stale single-frame skinning. Corrected Marta’s mirrored plait and pouch, scale and open hammer grip. Checked Erik’s cap, sculpted ear rims, swept temple hair, beard contour and both uncovered jaw profiles. Removed the double skin tint below his beard. See the [review checklist](../../../../art/village-cast/README.md#review-every-character).
- Physical phone performance and the complete crowd comparison remain open in 3.3. The next equipment check is Runa’s pack.

### Trail pack evidence

For 1.7–1.8 the Mac field-kit proof passed at 480 × 852 and 1280 × 800. Reviewed three bag silhouettes, straps, buckle placement and bedroll in rear and profile captures while walking, running and bending. The initial braid collapsed in profile. The final drape retains the offsets of the individual strands above the flap.

Inspected twenty samples each of Walk and Run on the largest pack. The base moved 0.0259 units vertically on a walk and 0.0427 on a run. Repeated phase zero matched the loop end and an idle phase change left the attachment still. Mac runa-stride, carry-fish and troll-cave passed at 1280 × 800. The shoulder response comes from the same clipped stride as the traveller, so it requires no saved physics state. Physical handset and Web performance remain unmeasured.

For 1.9 compared Pack2Walk06 and Pack2Run09 before and after refitting the leather around the chest. The open loop in profile closed. Checked the new front captures for all three tiers, side and bending views and the largest pack in motion. Mac field-kit passed at 480 × 852 and 1280 × 800 with unchanged travel and rest checks. Mac runa-stride passed at 1280 × 800.

### Liv and Nils

- For 2.1 inspected [both references and rigs](../../../../art/village-cast/README.md), front, both profiles, back, fingers, faces and movement. Reworked Liv’s jaw seam and bun, Nils’s cap, hair and temple coverage and both ear rims. glTF validation reported no errors or warnings. The two Node checks passed and repeating the import matched all eight outputs byte for byte. Liv uses 247,478 bytes and Nils 242,470. The shared colour and relief PNGs now total 12.54 MB.
- Population and crew passed in the Mac player at 480 × 852 and 1280 × 800. Reviewed portraits, walking, rear turns, log support, hammer lift and strike, gathering and tool pickup. Increased Nils’s profile depth after the first bounds check. Verified separate wool colours on Gunnar, Sten, Arne and Bo. Heights were 0.929 for Liv and 0.964 for Nils beside Runa at 0.972. Sampling 512 poses took 11.5–11.7 ms per character excluding drawing. The respective vertex and index buffers used 924,278 and 904,510 bytes. Runa-stride passed at 1280 × 800. Physical device and full crowd costs remain open in 3.3.

### Signe and Ida

- For 2.2 reviewed [both reference sheets and textured masters](../../../../art/village-cast/README.md), front, both sides, back, uncovered jaw, hands, walking, running and waving. Fitted Signe’s braided band over her bob, filled out Ida’s curls and adjusted her profile depth. Restored toe clearance after the Walk check caught a longer boot. Both masters passed glTF validation without errors or warnings. The two Node checks passed and repeating the import reproduced all ten outputs exactly.
- The player adds 635 vertices for the inside of Signe’s split tunic. Matching its triangles exactly to the outside fixed speckling and kept the hem visible from below during hammer work. Signe uses 11,253 vertices and 295,296 bytes on disk. Ida uses 10,280 and 270,998. The two PNGs total 14.46 MB. The rig and motion data are unchanged.
- Mac population and crew passed at 480 × 852 and 1280 × 800. Checked portraits and alternate wool, turns, walking, log carrying, hammer lift and impact, tool pickup and gathering. Heights were Signe 1.006, Runa 0.972, Ida 0.919. Sampling 512 poses took 11.5–12.2 ms per character excluding drawing. Vertex and index buffers occupied 1,105,224 and 1,010,870 bytes respectively. Physical phone and full crowd performance remain open under 3.3.

### Oskar and Freja

- For 2.3 reviewed [the two sheets and masters](../../../../art/village-cast/README.md), front, both sides, back, faces with the hair hidden, hands, gait and wave. Refit the cap to the nape, softened the painted cheek shadow, filled the temples beneath the kerchief and shaped the knot. Moved Oskar’s floating knee patches into the trouser colour and relief maps. Both GLBs passed glTF validation without errors or warnings. The two Node checks passed, including palm thickness for all eight villagers. Repeating the import matched all twelve files byte for byte.
- Oskar uses 10,084 vertices and 267,118 bytes on disk. Freja uses 11,568 with the coat lining and 305,382 bytes. The two 1584 × 3168 PNGs total 16.46 MB. The Mac build reports 25.5 MB for each imported texture. Check texture dimensions before adding the eighth row as it would exceed the 4096 pixel import limit.
- Population and crew passed in the Mac player at 480 × 852 and 1280 × 800. Checked portraits, alternate wool, turns, walking, log support, hammer lift and strike, gathering and tool pickup. Heights were Oskar 1.032, Runa 0.972, Freja 0.974. Vertex and index buffers occupied 992,878 and 1,137,990 bytes for the pair respectively. With other work running, 512 pose samples took 20.6 and 14.6 ms and Signe reached 105.3 ms. An isolated repeat measured 11.6, 11.8 and 12.7 ms respectively. This excludes drawing. Physical phone and full crowd performance remain open under 3.3.

### Astrid and Ingrid

- For 2.4 reviewed [the two sheets and masters](../../../../art/village-cast/README.md), front, both sides, back, faces with the hair hidden, hands, gait and wave. Corrected Astrid’s boot placement after the Walk check, rounded Ingrid’s low bun, closed the gap at the back of her collar and fitted the split coat panels through a stride and hammer swing. Both GLBs passed glTF validation without errors or warnings. The two Node checks passed and a repeat import matched all fourteen files byte for byte.
- Astrid uses 10,300 vertices and 271,744 bytes in the player. Ingrid uses 280,208 bytes including her coat lining. The shared PNGs total 18.40 MB. Four columns keep 27 tiles within the 4096 pixel import limit. The current 2112 × 2640 textures each occupy 28.4 MB in the Mac build report. Compared all 528 rows of each of the 17 previous padded tiles against 56426a37 using pngjs. Both colour and relief matched exactly.
- Mac population and crew passed at 480 × 852 and 1280 × 800. Runa-stride passed at 1280 × 800. Checked all fitted portraits, alternate wool, turns, walking, log carrying, hammer lift and strike, gathering, tool pickup and Runa in motion. Heights were Astrid 0.952, Runa 0.972 and Ingrid 0.995. Sampling 512 poses took 11.6–12.5 ms per character excluding drawing. Vertex and index buffers occupied 1,013,056 and 1,049,024 bytes respectively. Physical phone and full crowd performance remain open under 3.3.

### Leif and the merchant

- For 2.5 checked [the two drawings and masters](../../../../art/village-cast/README.md) from the front, both sides and back, including bare faces, palms, waving and locomotion. Tucked Leif’s forelock under his cap, filled out the nape after Ebbe failed the depth check and adjusted the merchant’s coat panels through a stride. Both GLBs passed glTF validation without warnings or errors.
- Both Node checks passed. A repeat import matched all sixteen outputs byte for byte. Compared every row of all 19 previous padded tiles on both maps against aed12c9a with pngjs. All matched. Leif uses 11,685 vertices and 306,876 bytes in the player. The merchant uses 11,186 vertices and 294,368 bytes including coat lining. The shared maps now measure 2112 × 3168.
- Mac population, crew and nearby passed at 480 × 852 and 1280 × 800. Reviewed portraits including Ebbe and Kasper, turns, walking, log carrying, hammer lift and strike, gathering, tool pickup and trading post entry. Heights were Leif 0.931, Runa 0.972 and merchant 0.969. Vertex and index buffers occupied 1,147,908 and 1,099,472 bytes respectively. Sampling 512 poses took about 12 ms each excluding drawing. Mac runa-stride passed at 1280 × 800. Physical phone and full crowd performance remain open under 3.3.

### Alva, Tor and Birk

- For 3.1 compared the [three sheets and masters](../../../../art/village-cast/README.md) at the crown, shoulder, waist, hand and sole. Reviewed the front, both profiles, back, faces without hair, palms, waving and locomotion. Tucked the hair under the scarf and brims, removed a painted shadow from Alva’s jaw and corrected the double tint on the men’s trousers. Adjusted depth after Mads and Svend failed the player bounds check.
- All three GLBs passed glTF validation without errors or warnings. Both Node checks passed. Repeating the import reproduced all nineteen outputs byte for byte. All 21 prior padded tiles matched 4313f788 on both maps using pngjs. Alva uses 10,475 vertices and 277,112 bytes, Tor 9,722 and 257,348, Birk 9,892 and 261,340. Both maps together use 23.29 MB on disk.
- Mac population and crew passed at 480 × 852 and 1280 × 800. Inspected portraits beside Runa, alternate clothing, walking, turning, log support, hammer lift and strike, gathering and tool pickup. Heights were Alva 0.935, Tor 1.024 and Birk 0.943 beside Runa 0.972. Vertex and index buffers occupied 1,031,024, 957,044 and 973,276 bytes respectively. Sampling 512 poses took 11.7–12.4 ms per character excluding drawing. Physical phone and full crowd performance remain open under 3.3.

### Rune, Solveig and the surveyor

- For 3.2 compared [the three reference sheets and masters](../../../../art/village-cast/README.md) at the face, shoulder, hand, belt and sole. Inspected both profiles, back, bare faces, palms, waving, walks and runs. Refitted Rune’s moustache, cleared painted hair from both foreheads and held the centre back of the surveyor’s coat to the pelvis after checking the turn. All three masters passed glTF validation without errors or warnings.
- Both Node checks passed. The repeat import matched all 22 outputs byte for byte. All 24 previous padded tiles on both maps matched ccca961d using pngjs. Both maps now measure 2112 × 3696, totalling 26.23 MB as PNGs. The Mac build reports 39.7 MB for each. The player uses 10,482 vertices and 276,426 bytes for Rune, 9,516 and 250,848 for Solveig and 9,865 and 258,802 for the surveyor including coat linings.
- Mac population, crew and childhood passed at 480 × 852 and 1280 × 800. Nearby passed at 1280 × 800. Reviewed portraits, walking, turning, loads, hammer lift and strike, gathering, tool pickup and both hosts inside their rooms. Heights were Rune 1.016, Solveig 0.979, surveyor 0.992 and Runa 0.972. Vertex and index buffers occupied 1,030,842, 935,712 and 968,794 bytes respectively. Sampling 512 poses took 11.6–13.7 ms per character excluding drawing. Full crowd and physical phone performance remain open.

### Crowd comparison and recovery

For 3.3 the Mac population and crew checks on 34a02a50 covered eight further welcomes, the restored 16-person roster, both pages, tool pickup and work. The crowd check passed at 1280 × 800 and 480 × 852. Inspected People, morning and day-two reload after damaging the newest test checkpoint. The original eight-person settlement remained available. The dialogue and People portraits retain their illustrated style.

For 3.3a build the Mac proof player and run `-valleyScenario cast-crowd`. For the earlier build, apply only the two proof file changes to 3a73b9d6 before building. Run three times per size and build, alternating the starting build between pairs. The table shows the median of each run statistic in milliseconds for the earlier and fitted builds. Each sample covers 120 consecutive Update intervals after ten warm-up intervals. Captures and turns happen outside those windows.

| Screen and scene | Earlier median | Fitted median | Earlier p95 | Fitted p95 |
| --- | ---: | ---: | ---: | ---: |
| 1280 × 800 village | 25.21 | 25.34 | 34.00 | 34.14 |
| 1280 × 800 staged walk | 23.46 | 23.66 | 26.29 | 29.32 |
| 480 × 852 village | 16.68 | 16.68 | 17.61 | 17.46 |
| 480 × 852 staged walk | 16.67 | 16.93 | 24.72 | 26.86 |

The full village clustered at doors and produced 22.0 units walked and 3,840 close pairs across samples. The second pass moves the whole cast in the clearing with the simulation held. Every resident requested a pose, the 32 measured workers travelled 172.8 units with zero close pairs and all four bearings were inspected at both sizes in both builds. A few foreground trees obscure individual walkers from the side.

Village medians were close. The staged walk had higher p95 intervals at both sizes. Runs varied, with the fitted portrait walk medians spanning 16.67–24.96 ms and an isolated 91.49 ms interval. The Mac build reports 39.7 MB per shared map compared with 9.6 MB previously. These are Mac timings and build sizes. Physical handset and browser costs remain unmeasured.

For the four camera views, Turn now refreshes once at zero elapsed time with full motion. Reduced motion had attenuated the stride during inspection. This change happens after sampling and leaves the timing series above intact.

### Final replacement checks

Removed Tools/Marta, the provisional mesh reader and pose path, the duplicate fitted roster and the obsolete fabric shading. The player proof enumerates the live cast directly. All 18 villager sheets and rigged GLBs have matching game imports. The largest mesh is Leif at 11,685 vertices.

- In Tools/Runa, run `node check-study.mjs`, `node check-cast.mjs` and `npm run build`. All 22 output hashes matched the committed files.
- Built ValleyBuild.ProofMac with Unity 6000.3.31f1. All 161 portrait population images matched the pre-removal captures byte for byte, including 90 individual walk, turn, carry, lift and strike images.
- Passed population, crew, childhood, field-kit, crowd and cast-crowd at 480 × 852 and 1280 × 800. Also passed carry-fish, fishing-hands, troll-cave and runa-stride at 1280 × 800. Inspected both indoor hosts, the crowd, grips, clothes and pack in the player.
- Rechecked the corrected four bearings against the earlier cast at both sizes. Each first bearing exactly matched its last moving frame. One additional desktop village run recorded an isolated 573 ms interval. The short comparison cannot attribute that stall. Handset and browser performance remain open measurements.
