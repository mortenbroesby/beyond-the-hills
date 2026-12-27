## 1. Selection and setting
- [x] 1.1 Cover the new bank, open approach and existing mill progression.
- [x] 1.2 Render a miller's cottage with a working wheel.
- [x] 1.3 Route building hits to safe inspection in solo, personal and village views.
- [x] 1.4 Exercise every building kind, bearings, map controls, starts and the mill story. Record captures and limitations.

## Evidence

- `dotnet run --project Tests -c Release` passed. The new distance test failed at the original bank. The mill moved from row −8 to −14 and the hub from −14 to −8. The ordinary village check reveals the farther bank before checking farm and bridge access.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, standalone `-valleyScenario building-taps` at [390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/InspectMill.png), [844×390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/WidePost.png) and [1440×900](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/DesktopMill.jpg). Fresh solo arrival, doors and travel choices, then a prepared fixture with all 21 completed kinds from all four bearings in both roles, stakes and a dismantling shell. Inspected full layouts. The mill choices share a bottom panel and the post uses one centred panel.
- `millstory` at 844×390 passed through recovery, [repair](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/RunningMill.jpg), wheel selection and flour. `dock` passed both phone orientations, including tree and bank choices, walking, camp, founding and the stick anchored at lower left at rest, while dragging and on release on both sides of founding.
- Scripted taps in Mac windows. Physical touch, WebGL and every possible occlusion remain unverified.
