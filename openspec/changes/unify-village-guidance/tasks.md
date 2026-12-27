## 1. Cohesive experience
- [x] 1.1 Align first-year setup, family, winter and readiness controls and player checks.
- [x] 1.2 Update the playable guide and instructions with verified consequences and housing choices.
- [x] 1.3 Check rendered layouts, changes of state, roles, navigation, save and temporary-session isolation. Record evidence and limits.

## Evidence

Unity 6000.3.31f1 Mac standalone on the PR branch. Ran `ValleyBuild.Mac` and `-valleyScenario village-choices` at 390×844, 844×390 and 1440×900. The setup route chooses a [short year](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/FirstYear.jpg) and saves. The prepared Village fixture checks [family choices](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/BirthsOn.png), Back, Readiness, [heating off](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/HeatingOff.png), [heating on](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/WideHeating.png) and the [guide](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/HomesGuide.png). Controls stay in their panel footers. The reader keeps its own navigation and scroll bar.

Ran `pacing`, `families`, `household` and `winter` in portrait for season rollover, role restrictions, automatic growth, temporary checkpoint isolation, reserve changes and save recovery. A fresh River Meadow `dock` run in each phone orientation showed the stick anchored to the lower left at rest, during drag and after release, both solo and founded. These are scripted controls in Mac windows. Physical touch, WebGL and a human comprehension test remain unverified.
