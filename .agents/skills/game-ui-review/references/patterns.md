# Design evidence and transfer limits

Use these as comparisons for a specific choice. Keep the project's art and simulation independent.

| Source | Design test in this game |
|---|---|
| [Xbox 114, UI context](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/114) | Can a first-time player say what pressing the control will do before acting? Explain the difference between selecting a site and committing it. |
| [Xbox 112, UI navigation](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/112) | Track Back, focus, cancellation and repeated placement across equivalent screens. Keep settings reachable before play. |
| [Nielsen Norman Group, progressive disclosure](https://www.nngroup.com/articles/progressive-disclosure/) | Defer specialised details. Name the parent for the choices inside. Compare finding the first action and repeating it ten times. |
| [Apple, buttons](https://developer.apple.com/design/human-interface-guidelines/buttons) and [NN/g, testing icons](https://www.nngroup.com/articles/how-to-test-digital-icons/) | Test whether people can identify the picture and separately predict its function. A clock can read as time without implying pause. Ask before tapping, then check recall. |
| [Android accessibility](https://developer.android.com/guide/topics/ui/accessibility/apps), [Xbox text display](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/101) and [WCAG contrast](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html) | Use 48 dp for Android target checks and 4.5 to 1 as the ordinary text benchmark. Measure the rendered target, including invisible padding. Unity layout units, framebuffer pixels and device-independent units differ. Check the host scale before claiming compliance. |
| [Timberborn toolbar](https://timberborn.wiki.gg/wiki/Category%3AToolbar) and [interface history](https://timberborn.wiki.gg/wiki/Functional_Update_History) | Recognisable group icons open a related strip. Use consistent placement and visual tooltips for learning. On touch, make the first tap reveal choices with words. Avoid shrinking an entire desktop toolbar to fit a phone. |
| [Timberborn developer notes](https://store.steampowered.com/news/posts/?appgroupname=Timberborn&appids=1062090&enddate=1775645698&feed=steam_community_announcements) | A map with no suitable terrain can omit an impossible building. Distinguish that from a temporary shortage, where the reason matters. |
| [Stardew Valley mobile controls](https://stardewvalleywiki.com/Mobile_Controls) | A target can suggest the tool. In this game movement alone must never authorise taking resources or engaging an enemy. |
| [Factorio, tips and tricks](https://www.factorio.com/blog/post/fff-361) | Offer a relevant explanation near the decision, then let the player revisit it. Avoid opening a tutorial on every visit. |

For a fresh comparison, record the game, platform, input, task, available clues, press sequence and mismatch with this game. Distinguish developer accounts, community documentation and direct observation. Recheck evolving behaviour before making version-specific claims.
