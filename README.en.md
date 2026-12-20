# Cat Chaos · 猫猫拆家模拟器

[简体中文](README.md) · **English**

**v0.2 — The Owner Is on Patrol** · Unity 6000.3.23f1 · URP · C#

You’re an orange tabby with three minutes and 50 things to wreck. Smash the fish tank and your owner will come running. Can you slip out of sight, keep your combo going, and get back to bed before time runs out? Pretending to be asleep earns you **500 bonus points**.

![The owner walks in to investigate while the tabby prepares to bolt from the coffee table](docs/screenshots/patrol.png)

## Run the game in Unity

1. Clone this repository and add its root folder to Unity Hub.
2. Open the project with Unity **6000.3.23f1** and let Unity finish importing packages and assets.
3. Open [SampleScene](Assets/Scenes/SampleScene.unity) and click **Play**. The room and characters appear when Play Mode starts.
4. Click inside the Game view and press **Enter** to start a round. The in-game interface is in Simplified Chinese.

## Controls

| Input | Action |
| --- | --- |
| WASD or arrow keys | Move relative to the camera |
| Space | Jump or climb out of a box |
| J or left mouse button | Swipe with your paw. Hold to keep swiping. |
| E | Hide in a striped box, climb out, or pretend to sleep by your bed |
| Hold the right mouse button and drag | Orbit and tilt the camera |
| Q / F | Rotate the camera left or right |
| Scroll wheel / C | Zoom / reset the camera |
| P or Esc | Pause or resume |
| R | Restart from the pause or results screen |
| M | Mute or unmute |

## Tips for your first round

- **Start at the coffee table.** Each object scores once. Wreck another within 2.6 seconds to keep your combo going and raise the multiplier by 10%, up to 2×.
- **Listen for the doorbell.** When the noise meter fills, you have two seconds before your owner walks in. Quiet cats still have to dodge the occasional patrol.
- **Break line of sight.** Duck behind furniture, jump onto the kitchen counter, or hide in an open box with teal stripes. The clock keeps ticking while you hide.
- **Grab the blue fish** on the kitchen counter for 16 seconds of faster running, higher jumps, and longer reach.
- **Know when to call it a night.** The first two catches each cost 15 seconds and end your combo and power-up. The third catch ends the round. Follow the upper-right arrow to your bed and press **E** before the timer hits zero to claim the bonus.

| Hiding in a cardboard box | Smashing the fish tank |
| --- | --- |
| ![The tabby peeks out of a striped box as the owner walks past](docs/screenshots/hide.png) | ![Water splashes over the tabby as the fish tank breaks](docs/screenshots/aquarium.png) |

[Gameplay and project structure (Chinese)](猫猫拆家模拟器.md) · [Game source](Assets/CatChaos) · [Font license](Assets/StreamingAssets/CatChaos-Font-License.txt)
