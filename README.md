![ZONE 51 cover](docs/images/zone51-cover.jpg)
# ZONE 51

**A first-person survival horror prototype.** Explore a remote road at night, manage your flashlight, and never stay in the dark for too long.

## Play / Download

- **Play on itch.io:** [ZONE 51 on itch.io](https://eden77-rgb.itch.io/zone-51)
- **Download a build:** [GitHub Release v0.1.0-prototype](https://github.com/eden77-rgb/zone51/releases/tag/v0.1.0-prototype)

## About

ZONE 51 is a survival horror prototype built around light management. Your flashlight battery is limited, batteries can be picked up to recharge it, and active streetlights provide safe areas. Stay in the darkness for too long and a creature will appear and hunt you down.

![ZONE 51 gameplay atmosphere](docs/images/zone51-gameplay.jpg)

## Features

- First-person exploration in a nighttime environment.
- Flashlight with a battery that drains while switched on.
- Collectible batteries to recharge the flashlight.
- Flickering streetlights that mark safe areas.
- A shadow creature that appears after prolonged exposure to darkness and can chase the player.
- Fear effects, including camera shake and field-of-view changes.
- Find a key to unlock a passage and reach an indoor scene.
- Separate outdoor and indoor ambient audio.

## Controls

| Action | Key |
| --- | --- |
| Move | `W` `A` `S` `D` |
| Look | Mouse |
| Run | `Left Shift` |
| Toggle flashlight | `F` |
| Enter through the door | `E` near the door |

## Open the project in Unity

1. Clone or download this repository.
2. Open the project folder in **Unity Hub**.
3. Use **Unity 6.0.38f1** (see `ProjectSettings/ProjectVersion.txt`).
4. Let Unity install the required packages, then launch the `Menu` scene.

The scenes included in the build settings are `Menu`, `prototype_main`, and `inside`. This repository contains the Unity project. To play without opening the editor, use one of the published builds linked above.

## Tech stack

- Unity 6.0.38f1
- C#
- Universal Render Pipeline (URP) 17.0.3
- Unity Splines 2.7.2
- Unity UI (uGUI)

## Project status

ZONE 51 is a work-in-progress prototype. Its core mechanics and initial scenes are in place; the Settings option in the main menu is not enabled yet.
