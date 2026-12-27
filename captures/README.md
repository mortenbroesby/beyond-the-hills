# Player evidence

[Browse the historical gallery](https://github.com/mortenbroesby/beyond-the-hills/tree/7076672b3964814a3e84a055bafcec4b6165750c/captures) for screenshots, animations and recordings through PR #289. The links in earlier reports point to that same snapshot. The current checkout keeps the written reports and data.

To view an original file offline with that revision available locally, extract it outside the checkout. For example, this writes the River Meadow timelapse to a temporary directory.

```sh
out=$(mktemp -d)
git show 7076672:captures/LivingVillage/Hour.mp4 > "$out/Hour.mp4"
```
