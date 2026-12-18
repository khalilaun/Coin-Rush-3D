# Coin Rush 3D
**A timed 3D coin collection game** · Unity 6 · C# · Khalil Aun

**[Download for Mac](https://github.com/khalilaun/Coin-Rush-3D/releases/download/v1.0.0/Coin-Rush-3D-Mac.zip)** · Unzip and open the app. Unity is not required.

Collect ten coins in each of five levels. The first gives you two minutes, and the others give you 135 seconds. Navigate a woodland obstacle course while avoiding moving hazards that take time off the clock.

<a href="./Gameplay.png?raw=true"><img src="./Gameplay.png" alt="Coin Rush 3D gameplay" width="720"></a>

[Open full-resolution gameplay screenshot](./Gameplay.png?raw=true)

## How to play

Move the camera to scout your route. Jump onto platforms and watch the timing of each obstacle before crossing.

| Control | Action |
| --- | --- |
| WASD | Move |
| Mouse | Look around |
| Space | Jump |
| Esc or P | Pause |
| V | Switch camera view |

## How it works

The game manager tracks the remaining time and collected coins. Moving hazards subtract time on contact, so a risky shortcut can cost more time than it saves.

[Read the implementation in RushAdventure.cs](RushAdventure.cs)

## Run the project

1. [Download the Unity project](Coin-Rush-3D.zip) and extract it.
2. In Unity Hub, select **Add project from disk** and choose the extracted folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open with Unity **6000.3.26f1** and let the packages import.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

The C# files above are included for quick review. The ZIP contains the full project with its scene, scripts, assets and settings.

## Screenshots

<a href="./Menu.png?raw=true"><img src="./Menu.png" alt="Coin Rush 3D menu" width="720"></a>
